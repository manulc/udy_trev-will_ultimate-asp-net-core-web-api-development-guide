using HotelListing.Api.Core.Contracts;
using HotelListing.Api.Core.Models.User;
using Microsoft.AspNetCore.Mvc;

namespace HotelListing.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountsController : ControllerBase
    {
        private readonly IAuthManagerService _authManager;
        private readonly ILogger<AccountsController> _logger;

        public AccountsController(IAuthManagerService authManager, ILogger<AccountsController> logger)
        {
            _authManager = authManager;
            _logger = logger;
        }

        // POST: /api/Account/register
        // Nota: Cuando un método handler puede devolver más de un código de respuesta, es útil indicarlos de esta forma
        // para que aparezcan en la documentación de Swagger.
        // Nota: El Atributo o Decorador "FromBody" indica que los datos únicamente pueden recibirse desde el cuerpo o body de la petición http.
        [HttpPost]
        [Route("register")]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        public async Task<ActionResult> Register([FromBody] RegisterUserDto registerUserDto)
        {
            _logger.LogInformation($"Registration Attempt for {registerUserDto.Email}");

            var errors = await _authManager.Register(registerUserDto);

            if (errors.Any())
            {
                foreach (var error in errors)
                    ModelState.AddModelError(error.Code, error.Description);

                return BadRequest(ModelState);
            }

            return StatusCode(StatusCodes.Status201Created);

            // Se comenta porque ahora usamos un manejador global de exepciones.
            /*try
            {
                // ...
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Something went wrong in the {nameof(Register)} - User Registration attempt for {registerUserDto.Email}");

                return Problem($"Something went wrong in the {nameof(Register)}. Please, contact support.", statusCode: 500);
            }*/
            
        }

        // POST: /api/Account/login
        [HttpPost]
        [Route("login")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult> Login([FromBody] LoginUserDto loginUserDto)
        {
            _logger.LogInformation($"Login Attempt for {loginUserDto.Email}");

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