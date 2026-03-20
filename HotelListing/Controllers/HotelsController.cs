using HotelListing.Data;
using Microsoft.AspNetCore.Mvc;

namespace HotelListing.Controllers;

[Route("api/[controller]")]
[ApiController]
public class HotelsController : ControllerBase
{
    private static List<Hotel> _hotels =
    [
        new()
        {
            Id = 1,
            Name = "Grand Plaza",
            Address = "123 Main St",
            Rating = 4.6
        },

        new()
        {
            Id = 2,
            Name = "Ocean View",
            Address = "456 Beach Rd",
            Rating = 4.8
        }
    ];

    [HttpGet]
    public ActionResult<IEnumerable<Hotel>> Get()
    {
        return Ok(_hotels);
    }

    [HttpGet("{id}")]
    public ActionResult<Hotel> Get(int id)
    {
        var hotel = _hotels.FirstOrDefault(h => h.Id == id);
        if (hotel == null)
            return NotFound();
        return Ok(hotel);
    }

    [HttpPost]
    public ActionResult<Hotel> Post([FromBody] Hotel newHotel)
    {
        if (_hotels.Any(h => h.Id == newHotel.Id))
            return BadRequest($"Hotel with id {newHotel.Id} already exists");
        _hotels.Add(newHotel);
        return CreatedAtAction(nameof(Get), new { id = newHotel.Id }, newHotel);
    }

    [HttpPut("{id}")]
    public ActionResult Put(int id, [FromBody] Hotel updatedHotel)
    {
        var existingHotel = _hotels.FirstOrDefault(h => h.Id == id);
        if (existingHotel == null)
            return NotFound();
        
        existingHotel.Name = updatedHotel.Name;
        existingHotel.Address = updatedHotel.Address;
        existingHotel.Rating = updatedHotel.Rating;
        return NoContent();
    }

    [HttpDelete("{id}")]
    public ActionResult Delete(int id)
    {
        var existingHotel = _hotels.FirstOrDefault(h => h.Id == id);
        if (existingHotel == null)
            return NotFound(new { message = $"Hotel with id {id} does not exist." });
        _hotels.Remove(existingHotel);
        return NoContent();
    }
}