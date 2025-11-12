using HotelListing.Api.Contracts;
using HotelListing.Api.Models.User;
using Microsoft.AspNetCore.Mvc;

namespace HotelListing.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountsController : ControllerBase
    {
        private readonly IAuthManager _authManager;

        public AccountsController(IAuthManager authManager) => _authManager = authManager;

        // POST: /api/Account/register
        // Nota: Cuando un método handler puede devolver más de un código de respuesta, es útil indicarlos de esta forma
        // para que aparezcan en la documentación de Swagger.
        // Nota: El Atributo o Decorador "FromBody" indica que los datos únicamente pueden recibirse desde el cuerpo o body de la petición http.
        [HttpPost]
        [Route("register")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        public async Task<ActionResult> Register([FromBody] RegisterUserDto registerUserDto)
        {
            var errors = await _authManager.Register(registerUserDto);

            if (errors.Any())
            {
                foreach (var error in errors)
                    ModelState.AddModelError(error.Code, error.Description);

                return BadRequest(ModelState);
            }

            return StatusCode(StatusCodes.Status201Created);
        }

        // POST: /api/Account/login
        [HttpPost]
        [Route("login")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult> Login([FromBody] LoginUserDto loginUserDto)
        {
            var jwtTokenDto = await _authManager.Login(loginUserDto);

            return jwtTokenDto != null ? Ok(jwtTokenDto) : Unauthorized();
        }

        // POST: /api/Account/refreshtoken
        [HttpPost]
        [Route("refreshtoken")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult> RefreshToken(JwtTokenDto jwtTokenDto)
        {
            var newJwtTokenDto = await _authManager.GenerateNewToken(jwtTokenDto);

            return newJwtTokenDto != null ? Ok(newJwtTokenDto) : Unauthorized();
        }
    }
}