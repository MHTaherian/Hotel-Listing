using HotelListing.Data;
using HotelListing.DTOs.Country;
using HotelListing.DTOs.Hotel;
using HotelListing.Services;
using HotelListing.Services.Countries;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelListing.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CountriesController(ICountriesService countriesService) : ControllerBase
{
    // GET: api/Countries
    [HttpGet]
    public async Task<ActionResult<IEnumerable<GetCountriesDto>>> GetCountries()
    {
        var countries = await countriesService.GetCountriesAsync();
        return Ok(countries);
    }

    // GET: api/Countries/5
    [HttpGet("{id}")]
    public async Task<ActionResult<GetCountryDto>> GetCountry(int id)
    {
        var country = await countriesService.GetCountryAsync(id);

        if (country == null)
            return NotFound();
        
        return Ok(country);
    }
    
    // PUT: api/Countries/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutCountry(int id, UpdateCountryDto updateDto)
    {
        if (id != updateDto.Id)
            return BadRequest();
        
        await countriesService.UpdateCountryAsync(id, updateDto);
        
        return NoContent();
    }
    
    // POST: api/Countries
    [HttpPost]
    public async Task<ActionResult<Country>> PostCountry(CreateCountryDto createDto)
    {
        var resultDto = await countriesService.CreateCountryAsync(createDto);

        return CreatedAtAction("GetCountry", new { id = resultDto.Id }, resultDto);
    }
    
    // DELETE: api/Countries/5
    [HttpDelete("{id}")]
    public async Task<ActionResult<Country>> DeleteCountry(int id)
    {
        await countriesService.DeleteCountryAsync(id);
        return NoContent();
    }
}