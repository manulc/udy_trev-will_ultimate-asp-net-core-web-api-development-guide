using Microsoft.AspNetCore.Mvc;
using HotelListing.Api.Data;
using HotelListing.Api.Contracts;
using AutoMapper;
using HotelListing.Api.Models.Hotel;
using Microsoft.AspNetCore.Authorization;

namespace HotelListing.Api.Controllers
{
    //[Authorize] // Si ponemos este Atributo o Decorador a nivel de clase Controlador, todos los endpoints del controlador estarán protegidos y requerirán autenticación.
    [Route("api/[controller]")]
    [ApiController]
    public class HotelsController : ControllerBase
    {
        private readonly IHotelsRepository _hotelsRepository;
        private readonly ICountriesRepository _countriesRepository;
        private readonly IMapper _mapper;

        public HotelsController(
            IHotelsRepository hotelsRepository,
            ICountriesRepository countriesRepository,
            IMapper mapper)
        {
            _hotelsRepository = hotelsRepository;
            _countriesRepository = countriesRepository;
            _mapper = mapper;
        }

        // GET: api/Hotels
        [HttpGet]
        public async Task<ActionResult<IEnumerable<HotelDto>>> GetHotels()
        {
            List<Hotel> hotels = await _hotelsRepository.GetAllAsync();

            // Nota: Si no se indica un código de respuesta http, por defecto es OK (200).
            return Ok(_mapper.Map<List<HotelDto>>(hotels)); // o directamente "return _mapper.Map<List<HotelDto>>(hotels);"
        }

        // GET: api/Hotels/5
        // Nota: Cuando un método handler puede devolver más de un código de respuesta, es útil indicarlos de esta forma
        // para que aparezcan en la documentación de Swagger.
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [HttpGet("{id}")]
        public async Task<ActionResult<HotelDto>> GetHotel(int id)
        {
            Hotel hotel = await _hotelsRepository.GetByIdAsync(id);

            if (hotel is null) // Equivalente a "hotel == null"
            {
                return NotFound();
            }

            // Nota: Si no se indica un código de respuesta http, por defecto es OK (200).
            return Ok(_mapper.Map<HotelDto>(hotel)); // o directamente "return _mapper.Map<HotelDto>(hotel);"
        }

        // PUT: api/Hotels/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [Authorize] // Este endpoint está protegido y requiere autenticación.
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("{id}")]
        public async Task<IActionResult> PutHotel(int id, RequestHotelDto updateHotelDto)
        {
            if (!await _countriesRepository.AnyAsync(country => country.Id == updateHotelDto.CountryId))
                return BadRequest();

            Hotel hotel = await _hotelsRepository.GetByIdAsync(id);

            if (hotel is null) // Equivalente a "hotel == null"
            {
                return NotFound();
            }

            // Mapea instancias en dirección updateHotelDto -> hotel.
            _mapper.Map(updateHotelDto, hotel);

            await _hotelsRepository.UpdateAsync(hotel);

            return NoContent();
        }

        // POST: api/Hotels
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [Authorize] // Este endpoint está protegido y requiere autenticación.
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost]
        public async Task<ActionResult<HotelDto>> PostHotel(RequestHotelDto createHotelDto)
        {
            if (!await _countriesRepository.AnyAsync(country => country.Id == createHotelDto.CountryId))
                return BadRequest();

            Hotel hotel = _mapper.Map<Hotel>(createHotelDto);

            await _hotelsRepository.CreateAsync(hotel);

            var hotelDto = _mapper.Map<HotelDto>(hotel);

            return CreatedAtAction("GetHotel", new { id = hotelDto.Id }, hotelDto);
        }

        // DELETE: api/Hotels/5
        [Authorize(Roles = "Administrator")] // Este endpoint está protegido y requiere autenticación y que el usuario autenticado tenga el role "Administrator".
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteHotel(int id)
        {
            Hotel hotel = await _hotelsRepository.GetByIdAsync(id);

            if (hotel is null) // Equivalente a "hotel == null"
            {
                return NotFound();
            }

            await _hotelsRepository.DeleteAsync(hotel);

            return NoContent();
        }

    }
}
