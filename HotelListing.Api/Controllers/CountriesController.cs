using Microsoft.AspNetCore.Mvc;
using HotelListing.Api.Data;
using HotelListing.Api.Models.Country;
using AutoMapper;
using HotelListing.Api.Contracts;

namespace HotelListing.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CountriesController : ControllerBase
    {
        private readonly ICountryRepository _countryRepository;
        private readonly IMapper _mapper;

        public CountriesController(ICountryRepository countryRepository, IMapper mapper)
        {
            _countryRepository = countryRepository;
            _mapper = mapper;
        }

        // GET: api/Countries
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CountryDto>>> GetCountries()
        {
            var countries = await _countryRepository.GetAllAsync();

            // Nota: Si no se indica un código de respuesta http, por defecto es OK (200).
            return _mapper.Map<List<CountryDto>>(countries); // o "return Ok(_mapper.Map<List<CountryDto>>(countries));"
        }

        // GET: api/Countries/5
        [HttpGet("{id}")]
        public async Task<ActionResult<CountryDetailsDto>> GetCountry(int id)
        {
            // Nota: Por defecto, EF no incluye los datos de las relaciones de las entidades. Para que se incluyan,
            // tenemos que indicarlo a través de su método "Include".
            var country = await _countryRepository.GetDetailsById(id);
                
            if (country == null)
            {
                return NotFound();
            }

            // Nota: Si no se indica un código de respuesta http, por defecto es OK (200).
            return _mapper.Map<CountryDetailsDto>(country); // o "return Ok(_mapper.Map<CountryDetailsDto>(country));"
        }

        // PUT: api/Countries/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCountry(int id, RequestCountryDto updateCountryDto)
        {
            var country = await _countryRepository.GetByIdAsync(id);

            if (country == null)
            {
                return NotFound();
            }

            // Mapea instancias en dirección updateCountryDto -> country.
            _mapper.Map(updateCountryDto, country);

            await _countryRepository.UpdateAsync(country);

            return NoContent();
        }

        // POST: api/Countries
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Country>> PostCountry(RequestCountryDto createCountryDto)
        {
            // Se comenta porque, ahora, en vez de realizar el mapeo manual, lo hacemos automáticamente a través de AutoMapper.
            /*var country = new Country
            {
                Name = createCountryDto.Name,
                ShortName = createCountryDto.ShortName
            };*/

            var country = _mapper.Map<Country>(createCountryDto);

            await _countryRepository.CreateAsync(country);

            var countryDto = _mapper.Map<CountryDto>(country);

            return CreatedAtAction("GetCountry", new { id = countryDto.Id }, countryDto);
        }

        // DELETE: api/Countries/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCountry(int id)
        {
            var country = await _countryRepository.GetByIdAsync(id);

            if (country == null)
            {
                return NotFound();
            }

            await _countryRepository.DeleteAsync(country);

            return NoContent();
        }
    }
}
