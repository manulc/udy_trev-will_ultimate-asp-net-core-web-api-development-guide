using Microsoft.AspNetCore.Mvc;
using HotelListing.Api.Data;
using HotelListing.Api.Models.Country;
using AutoMapper;
using HotelListing.Api.Contracts;
using Microsoft.AspNetCore.Authorization;

namespace HotelListing.Api.Controllers
{
    //[Authorize] // Si ponemos este Atributo o Decorador a nivel de clase Controlador, todos los endpoints del controlador estarán protegidos y requerirán autenticación.
    [Route("api/[controller]")]
    [ApiController]
    public class CountriesController : ControllerBase
    {
        private readonly ICountriesRepository _countriesRepository;
        private readonly IMapper _mapper;

        public CountriesController(ICountriesRepository countriesRepository, IMapper mapper)
        {
            _countriesRepository = countriesRepository;
            _mapper = mapper;
        }

        // GET: api/Countries
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CountryDto>>> GetCountries()
        {
            var countries = await _countriesRepository.GetAllAsync();

            // Nota: Si no se indica un código de respuesta http, por defecto es OK (200).
            return _mapper.Map<List<CountryDto>>(countries); // o "return Ok(_mapper.Map<List<CountryDto>>(countries));"
        }

        // GET: api/Countries/5
        // Nota: Cuando un método handler puede devolver más de un código de respuesta, es útil indicarlos de esta forma
        // para que aparezcan en la documentación de Swagger.
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [HttpGet("{id}")]
        public async Task<ActionResult<CountryDetailsDto>> GetCountry(int id)
        {
            // Nota: Por defecto, EF no incluye los datos de las relaciones de las entidades. Para que se incluyan,
            // tenemos que indicarlo a través de su método "Include".
            var country = await _countriesRepository.GetDetailsById(id);

            if (country == null)
            {
                return NotFound();
            }

            // Nota: Si no se indica un código de respuesta http, por defecto es OK (200).
            return _mapper.Map<CountryDetailsDto>(country); // o "return Ok(_mapper.Map<CountryDetailsDto>(country));"
        }

        // PUT: api/Countries/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [Authorize] // Este endpoint está protegido y requiere autenticación.
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCountry(int id, RequestCountryDto updateCountryDto)
        {
            var country = await _countriesRepository.GetByIdAsync(id);

            if (country == null)
            {
                return NotFound();
            }

            // Mapea instancias en dirección updateCountryDto -> country.
            _mapper.Map(updateCountryDto, country);

            await _countriesRepository.UpdateAsync(country);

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
            // Se comenta porque, ahora, en vez de realizar el mapeo manual, lo hacemos automáticamente a través de AutoMapper.
            /*var country = new Country
            {
                Name = createCountryDto.Name,
                ShortName = createCountryDto.ShortName
            };*/

            var country = _mapper.Map<Country>(createCountryDto);

            await _countriesRepository.CreateAsync(country);

            var countryDto = _mapper.Map<CountryDto>(country);

            return CreatedAtAction("GetCountry", new { id = countryDto.Id }, countryDto);
        }

        // DELETE: api/Countries/5
        [Authorize(Roles = "Administrator")] // Este endpoint está protegido y requiere autenticación y que el usuario autenticado tenga el role "Administrator".
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCountry(int id)
        {
            var country = await _countriesRepository.GetByIdAsync(id);

            if (country == null)
            {
                return NotFound();
            }

            await _countriesRepository.DeleteAsync(country);

            return NoContent();
        }
    }
}
