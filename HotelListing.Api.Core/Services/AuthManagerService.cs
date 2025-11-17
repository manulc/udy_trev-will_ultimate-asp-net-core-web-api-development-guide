using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AutoMapper;
using HotelListing.Api.Core.Contracts;
using HotelListing.Api.Data;
using HotelListing.Api.Core.Models.User;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;

namespace HotelListing.Api.Core.Services;

public class AuthManagerService : IAuthManagerService
{
    // Nota: Por convención de C#, las constantes se declaran usando PascalCase.
    // Nota: La palabra reservada "const" agrega implícitamente la palabra reservada "static". Por lo tanto, la constante pertenece a la clase.
    public const string LoginProvider = "HotelListingAPI";
    private const string TokenName = "RefreshToken";

    private readonly UserManager<ApiUser> _userManager;
    private readonly IMapper _mapper;
    private readonly IConfiguration _configuration;
    private readonly ILogger<AuthManagerService> _logger;
    private ApiUser _user;

    public AuthManagerService(
        UserManager<ApiUser> userManager,
        IMapper mapper,
        IConfiguration configuration,
        ILogger<AuthManagerService> logger)
    {
        _userManager = userManager;
        _mapper = mapper;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<IEnumerable<IdentityError>> Register(RegisterUserDto registerUserDto)
    {
        _user = _mapper.Map<ApiUser>(registerUserDto);

        // En nuestro caso, usamos el email de registro como el username del usuario.
        _user.UserName = registerUserDto.Email;

        // Nota: La contraseña que le pasemos a este método es validada por defecto y tiene que tener al menos una letra en minúscula, una letra en mayúscula, un caracter no alfanumérico y un número. 
        // Nota: Si la contraseña pasa las validaciones, es encriptada automáticamente por el método.
        // Nota: Este método también verifica que el username (en nuestro caso el email), no esté duplicado en la base de datos antes de crear un nuevo usuario.
        IdentityResult result = await _userManager.CreateAsync(_user, registerUserDto.Password);

        if (result.Succeeded)
            await _userManager.AddToRoleAsync(_user, "User");

        return result.Errors;
    }

    public async Task<JwtTokenDto> Login(LoginUserDto loginUserDto)
    {
        _logger.LogInformation($"Looking for user with email {loginUserDto.Email}.");

        _user = await _userManager.FindByEmailAsync(loginUserDto.Email);

        if (_user is null) // Equivalente a "user == null"
        {
            _logger.LogWarning($"User with email {loginUserDto.Email} was not found.");

            return null;   
        }

        bool isValidPassword = await _userManager.CheckPasswordAsync(_user, loginUserDto.Password);

        if (!isValidPassword)
            return null;

        string token = await GenerateToken();

        _logger.LogInformation($"Token generated successfully for user with email {loginUserDto.Email}.");

        return new JwtTokenDto
        {
            UserId = _user.Id,
            Token = token,
            RefreshToken = await CreateRefreshToken()
        };
    }

    public async Task<JwtTokenDto> GenerateNewToken(JwtTokenDto jwtTokenDto)
    {
        JwtSecurityTokenHandler jwtSecurityTokenHandler = new();
        JwtSecurityToken jwtSecurityToken = jwtSecurityTokenHandler.ReadJwtToken(jwtTokenDto.Token);

        // Obtenemos el valor del campo o propiedad (Claim) "sub" del token JWT recibido, que en nuestro caso se corresponde con
        // el email del usuario, para verificar si aún existe el usuario en la base de datos del sistema.
        // Nota: "Value" devuelve null en vez de lanzar una excepción en caso de no encontrarse ningún "claim" que cumpla la condición indicada.
        string username = jwtSecurityToken.Claims.FirstOrDefault(claim => claim.Type == JwtRegisteredClaimNames.Sub).Value;

        // Obtiene el usuario de la base de datos.
        _user = await _userManager.FindByNameAsync(username);

        // Nota: Estas verificaciones son personalizadas y no están "escritas en piedra".
        if (_user is null || _user.Id != jwtTokenDto.UserId) // "_user is null" es equivalente a "_user == null".
            return null;

        // Verifica el token de refresco JWT recibido con el que hay almacenado en la base de datos (tabla "AspNetUserTokens").
        bool isValidRefreshToken = await _userManager.VerifyUserTokenAsync(_user, LoginProvider, TokenName, jwtTokenDto.RefreshToken);

        if (!isValidRefreshToken)
        {
            // Invalida al usuario.
            await _userManager.UpdateSecurityStampAsync(_user);
            return null;
        }
        
        return new JwtTokenDto
        {
            UserId = _user.Id,
            Token = await GenerateToken(),
            RefreshToken = await CreateRefreshToken()
        };
    }


    private async Task<string> GenerateToken()
    {
        SymmetricSecurityKey symmetricSecurityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JwtSettings:Key"]));

        SigningCredentials signingCredentials = new SigningCredentials(symmetricSecurityKey, SecurityAlgorithms.HmacSha256);

        IList<string> roles = await _userManager.GetRolesAsync(_user);

        IList<Claim> roleClaims = roles.Select(role => new Claim(ClaimTypes.Role, role)).ToList();

        IList<Claim> userClaims = await _userManager.GetClaimsAsync(_user);

        IEnumerable<Claim> claims = new List<Claim>()
        {
            // Nota: En nuestro caso, los campos "Sub" y "Email" del token JWT son los mismos porque usamos el email del usuario como username (normlamente, el username se eatablece en el campo "Sub").
            new Claim(JwtRegisteredClaimNames.Sub, _user.Email),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(JwtRegisteredClaimNames.Email, _user.Email),
            // Opcionalmente, podemos agregar campos personalizados al token Jwt.
            new Claim("uid", _user.Id)
        }.Union(roleClaims).Union(userClaims);

        JwtSecurityToken token = new JwtSecurityToken(
            issuer: _configuration["JwtSettings:Issuer"],
            audience: _configuration["JwtSettings:Audience"],
            claims: claims,
            expires: DateTime.Now.AddMinutes(Convert.ToInt32(_configuration["JwtSettings:DurationInMinutes"])),
            signingCredentials: signingCredentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    // Se almacena en la base de datos (tabla "AspNetUserTokens") el último token de refresco JWT generado para luego poder
    // obtenerlo y verificarlo cuando se envíe una nueva petición http para generar un nuevo token JWT.
    private async Task<string> CreateRefreshToken()
    {
        // Elimina de la base de datos (tabla "AspNetUserTokens") el antiguo token de refresco JWT asociado al usuario autenticado,
        // al proveedor de login indicado en "LoginProvider" y al nombre del token indicado en "TokenName".
        await _userManager.RemoveAuthenticationTokenAsync(_user, LoginProvider, TokenName);

        // Genera un nuevo token, que será el nuevo token de refresco JWT, a partir del usuario autenticado, del proveedor de login
        // indicado en "LoginProvider" y del nombre del token indicado en "TokenName".
        string newToken = await _userManager.GenerateUserTokenAsync(_user, LoginProvider, TokenName);

        // Almacena en la base de datos (tabla "AspNetUserTokens") el nuevo token generado junto con el usuario autenticado, el proveedor
        // de login indicado en "LoginProvider" y el nombre del token indicado en "TokenName".
        await _userManager.SetAuthenticationTokenAsync(_user, LoginProvider, TokenName, newToken);

        return newToken;
    }
}