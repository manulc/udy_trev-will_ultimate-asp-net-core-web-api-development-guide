using HotelListing.Api.Data;
using Microsoft.AspNetCore.Mvc;

namespace HotelListing.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class HotelsController : ControllerBase
{
    private static List<Hotel> _hotels = new List<Hotel>
    {
        new Hotel { Id = 1, Name = "Grand Plaza", Address = "123 Main St", Rating = 4.5 },
        new Hotel { Id = 2, Name = "Ocean View", Address = "456 Beach Rd", Rating = 4.8 }
    };

    [HttpGet]
    public ActionResult<IEnumerable<Hotel>> Get() => Ok(_hotels);

    [HttpGet("{id}")]
    public ActionResult<Hotel> Get(int id)
    {
        var hotel = _hotels.FirstOrDefault(hotel => hotel.Id == id);

        return hotel is not null ? Ok(hotel) : NotFound();
    }

    [HttpPost]
    public ActionResult<Hotel> Post([FromBody] Hotel newHotel)
    {
        if (_hotels.Any(hotel => hotel.Id == newHotel.Id))
            return BadRequest("Hotel with this Id already exists");

        _hotels.Add(newHotel);

        return CreatedAtAction(nameof(Get), new { id = newHotel.Id }, newHotel);
    }

    [HttpPut("{id}")]
    public ActionResult Put(int id, [FromBody] Hotel updatedHotel)
    {
        var existingHotel = _hotels.Find(hotel => hotel.Id == id);
        if (existingHotel == null) // o "existingHotel is null"
            return NotFound();

        existingHotel.Name = updatedHotel.Name;
        existingHotel.Address = updatedHotel.Address;
        existingHotel.Rating = updatedHotel.Rating;

        return NoContent();
    }

    [HttpDelete("{id}")]
    public ActionResult Delete(int id)
    {
        var existingHotel = _hotels.FirstOrDefault(hotel => hotel.Id == id);
        if (existingHotel is null) // o "existingHotel == null"
            return NotFound(new { message = "Hotel not found" });

        _hotels.Remove(existingHotel);

        return NoContent();
    }

}
