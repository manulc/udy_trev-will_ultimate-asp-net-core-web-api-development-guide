using Microsoft.AspNetCore.Mvc;
using HotelListing.Api.Core.Models.Country;
using Microsoft.AspNetCore.Authorization;
using HotelListing.Api.Core.Models.Common;
using HotelListing.Api.Core.Contracts;

namespace HotelListing.Api.Controllers
{
    [ApiVersion("2.0")] // Atributo o Decorador que permite especificar la versión de la API a la que pertenece esta implementación.
    //[Authorize] // Si ponemos este Atributo o Decorador a nivel de clase Controlador, todos los endpoints del controlador estarán protegidos y requerirán autenticación.
    // Otra opción para indicar la versión de la API es a través de la url de la petición http.
    [Route("api/v{version:apiVersion}/countries")] // "Para usar esta versión, tenemos que pasar al parámetro de entrada "version:apiVersion" de la url la versión indicada en el Atributo o Decorador "ApiVersion" (2 0 2.0).
    [ApiController]
    public class CountriesControllerV2 : ControllerBase
    {
        private readonly ICountryService _countryService;

        public CountriesControllerV2(ICountryService countryService) => _countryService = countryService;

        // GET: api/Countries?PageNumber=0&PageSize=5
        // Paginación.
        // Nota: En este caso y a modo de ejemplo, el mapeao entre entidad y dto se hace en el método correspondiente del repositorio.
        // Nota: El Atributo o Decorador "FromQuery" indica que los datos únicamente pueden recibirse desde las queries de la url de la petición http.
        // Nota: Si no se indica un código de respuesta http, por defecto es OK (200).
        [HttpGet]
        public async Task<ActionResult<PageResultDto<CountryDto>>> GetCountries([FromQuery] QueryParametersDto queryParametersDto) =>
             await _countryService.GetAllAsync<CountryDto>(queryParametersDto); // o "Ok(await _countryService.GetAllAsync<CountryDto>(queryParametersDto));"

        // GET: api/Countries/5
        // Nota: Cuando un método handler puede devolver más de un código de respuesta, es útil indicarlos de esta forma
        // para que aparezcan en la documentación de Swagger.
        // Nota: Si no se indica un código de respuesta http, por defecto es OK (200).
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [HttpGet("{id}")]
        public async Task<ActionResult<CountryDetailsDto>> GetCountry(int id) => await _countryService.GetDetailsById(id); // o "return Ok(await _countryService.GetDetailsById(id));"

        // PUT: api/Countries/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [Authorize] // Este endpoint está protegido y requiere autenticación.
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCountry(int id, RequestCountryDto updateCountryDto)
        {
            // Forma simplificada de "await _countryService.UpdateAsync<RequestCountryDto>(id, updateCountryDto);"
            await _countryService.UpdateAsync(id, updateCountryDto);

            return NoContent();
        }

        // POST: api/Countries
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [Authorize] // Este endpoint está protegido y requiere autenticación.
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost]
        public async Task<ActionResult<CountryDto>> PostCountry(RequestCountryDto createCountryDto)
        {
            var countryDto = await _countryService.CreateAsync<RequestCountryDto, CountryDto>(createCountryDto);

            return CreatedAtAction(nameof(GetCountry), new { id = countryDto.Id }, countryDto);
        }

        // DELETE: api/Countries/5
        [Authorize(Roles = "Administrator")] // Este endpoint está protegido y requiere autenticación y que el usuario autenticado tenga el role "Administrator".
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCountry(int id)
        {
            await _countryService.DeleteByIdAsync(id);

            return NoContent();
        }
    }
}
