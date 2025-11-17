using Microsoft.AspNetCore.Mvc;
using HotelListing.Api.Core.Models.Hotel;
using Microsoft.AspNetCore.Authorization;
using HotelListing.Api.Core.Contracts;

namespace HotelListing.Api.Controllers
{
    //[Authorize] // Si ponemos este Atributo o Decorador a nivel de clase Controlador, todos los endpoints del controlador estarán protegidos y requerirán autenticación.
    [Route("api/[controller]")]
    [ApiController]
    public class HotelsController : ControllerBase
    {
        private readonly IHotelService _hotelService;

        public HotelsController(IHotelService hotelService) => _hotelService = hotelService;

        // GET: api/Hotels
        // Nota: Si no se indica un código de respuesta http, por defecto es OK (200).
        [HttpGet]
        public async Task<ActionResult<IEnumerable<HotelDto>>> GetHotels() => Ok(await _hotelService.GetAllAsync<HotelDto>()); // o directamente "await _hotelService.GetAllAsync<HotelDto>();"

        // GET: api/Hotels/5
        // Nota: Cuando un método handler puede devolver más de un código de respuesta, es útil indicarlos de esta forma
        // para que aparezcan en la documentación de Swagger.
        // Nota: Si no se indica un código de respuesta http, por defecto es OK (200).
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [HttpGet("{id}")]
        public async Task<ActionResult<HotelDto>> GetHotel(int id) => Ok(await _hotelService.GetByIdAsync<HotelDto>(id)); // o directamente "await _hotelService.GetByIdAsync<HotelDto>(id);"

        // PUT: api/Hotels/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [Authorize] // Este endpoint está protegido y requiere autenticación.
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("{id}")]
        public async Task<IActionResult> PutHotel(int id, RequestHotelDto updateHotelDto)
        {
            await _hotelService.UpdateAsync(id, updateHotelDto);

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
            var hotelDto = await _hotelService.CreateAsync(createHotelDto);

            return CreatedAtAction(nameof(GetHotel), new { id = hotelDto.Id }, hotelDto);
        }

        // DELETE: api/Hotels/5
        [Authorize(Roles = "Administrator")] // Este endpoint está protegido y requiere autenticación y que el usuario autenticado tenga el role "Administrator".
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteHotel(int id)
        {
            await _hotelService.DeleteByIdAsync(id);

            return NoContent();
        }
    }
}
