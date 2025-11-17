using Microsoft.AspNetCore.Mvc;
using HotelListing.Api.Core.Models.Country;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.OData.Query;
using HotelListing.Api.Core.Contracts;

namespace HotelListing.Api.Controllers
{
    // Atributo o Decorador que permite especificar la versión de la API a la que pertenece esta implementación.
    // Si queremos marcar una implementación como deprecada, pasamos el argumento de entrada "true" al parámetro "Deprecated" de este Atributo o Decorador.
    [ApiVersion("1.0", Deprecated = true)]
    //[Authorize] // Si ponemos este Atributo o Decorador a nivel de clase Controlador, todos los endpoints del controlador estarán protegidos y requerirán autenticación.
    // Otra opción para indicar la versión de la API es a través de la url de la petición http.
    [Route("api/v{version:apiVersion}/countries")] // "Para usar esta versión, tenemos que pasar al parámetro de entrada "version:apiVersion" de la url la versión indicada en el Atributo o Decorador "ApiVersion" (1 o 1.0).
    [ApiController]
    public class CountriesController : ControllerBase
    {
        private readonly ICountryService _countryService;

        public CountriesController(ICountryService countryService) => _countryService = countryService;

        // GET: api/Countries
        [HttpGet]
        // Atributo o Decorador para habilitar OData en este endpoint.
        // -> Selección de campos: ?$select=<field,field,...> (Ej: $select=name o $select=name,shortname).
        // -> Filtrado de datos: ?$filter=<condition> (Ej: $filter=name eq 'Bahamas').
        // -> Ordenación de los datos (por defecto de forma ascendente): ?$orderby=<fields> (Ej: $orderby=name).
        [EnableQuery]
        public async Task<ActionResult<IEnumerable<CountryDto>>> GetCountries()
        {
            // Nota: Si no se indica un código de respuesta http, por defecto es OK (200).
            return await _countryService.GetAllAsync<CountryDto>(); // o "return Ok(_countryService.GetAllAsync<CountryDto>());"
        }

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
