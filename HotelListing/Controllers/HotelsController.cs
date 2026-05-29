using HotelListing.Data;
using HotelListing.DTOs.Hotel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelListing.Controllers;

[Route("api/[controller]")]
[ApiController]
public class HotelsController(HotelListingDbContext dbContext) : ControllerBase
{
    // GET: api/Hotels
    [HttpGet]
    public async Task<ActionResult<IEnumerable<GetHotelsDto>>> GetHotels()
    {
        var hotels = await dbContext.Hotels.Select(h => new GetHotelsDto(
                h.Id, h.Name, h.Address, h.Rating, h.CountryId))
            // .Include(h => h.Country)
            .ToListAsync();
        return Ok(hotels);
    }
    
    // GET: api/Hotels/5
    [HttpGet("{id}")]
    public async Task<ActionResult<GetHotelDto>> GetHotel(int id)
    {
        // SELECT h.Id,
        // h.Name,
        // h.Address,
        // h.Rating,
        // c.Name FROM Hotels h
        // LEFT JOIN Countries c ON h.CountryId = c.CountryId
        // WHERE h.Id = @id;
        var hotel = await dbContext.Hotels
            .Where(h => h.Id == id)
            .Select(h => new GetHotelDto(
                h.Id, h.Name, h.Address, h.Rating, h.Country!.Name))
            .FirstOrDefaultAsync(h => h.Id == id);

        if (hotel == null)
            return NotFound();
        
        return Ok(hotel);
    }

    // POST: api/Hotels
    [HttpPost]
    public async Task<ActionResult<Hotel>> PostHotel(CreateHotelDto hotelDto)
    {
        var hotel = new Hotel
        {
            Name = hotelDto.Name,
            Address = hotelDto.Address,
            Rating = hotelDto.Rating,
            CountryId = hotelDto.CountryId
        };
        dbContext.Hotels.Add(hotel);
        await dbContext.SaveChangesAsync();
        return CreatedAtAction("GetHotel", new { id = hotel.Id }, hotel);
    }

// PUT: api/Hotels/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutHotel(int id, UpdateHotelDto hotelDto)
    {
        if (id != hotelDto.Id)
            return BadRequest();
        
        var hotel = await dbContext.Hotels.FindAsync(id);
        if (hotel == null)
            return NotFound();
        
        hotel.Update(hotelDto);
        
        dbContext.Entry(hotel).State = EntityState.Modified;

        try
        {
            await dbContext.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await HotelExistsAsync(id))
                return NotFound();

            throw;
        }
        return NoContent();
    }
    
    private async Task<bool> HotelExistsAsync(int id)
    {
        return await dbContext.Hotels.AnyAsync(e => e.Id == id);
    }

    // DELETE: api/Hotels/5
    [HttpDelete("{id}")]
    public async Task<ActionResult<Hotel>> DeleteHotel(int id)
    {
        var hotel = await dbContext.Hotels.FindAsync(id);

        if (hotel == null)
            return NotFound();
        
        dbContext.Hotels.Remove(hotel);
        await dbContext.SaveChangesAsync();
        return NoContent();
    }
}