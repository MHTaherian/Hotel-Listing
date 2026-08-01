using HotelListing.Data;
using HotelListing.DTOs.Country;
using HotelListing.DTOs.Hotel;
using Microsoft.EntityFrameworkCore;

namespace HotelListing.Services.Countries;

public class CountriesService(HotelListingDbContext dbContext) : ICountriesService
{
    public async Task<IEnumerable<GetCountriesDto>> GetCountriesAsync()
    {
        var countries = await dbContext.Countries
            .Select(c => new GetCountriesDto(c.CountryId, c.Name, c.ShortName))
            .ToListAsync();
        return countries;
    }

    public async Task<GetCountryDto?> GetCountryAsync(int id)
    {
        var country = await dbContext.Countries
            .Where(q => q.CountryId == id)
            .Select(c => new GetCountryDto(c.CountryId, c.Name, c.ShortName, 
                c.Hotels.Select(h => new GetHotelSlimDto(h.Id, h.Name, h.Address, h.Rating)).ToList()))
            .FirstOrDefaultAsync();
        return country;
    }

    public async Task<GetCountryDto> CreateCountryAsync(CreateCountryDto createDto)
    {
        var country = new Country()
        {
            Name = createDto.Name,
            ShortName = createDto.ShortName
        };
        dbContext.Countries.Add(country);
        await dbContext.SaveChangesAsync();

        var resultDto = new GetCountryDto(country.CountryId, country.Name, country.ShortName, []);
        return resultDto;
    }

    public async Task UpdateCountryAsync(int id, UpdateCountryDto updateDto)
    {
        var country = await dbContext.Countries.FindAsync(id);
        
        country.Name = updateDto.Name;
        country.ShortName = updateDto.ShortName;
        
        dbContext.Entry(country).State = EntityState.Modified;
        
        await dbContext.SaveChangesAsync();
    }

    public async Task DeleteCountryAsync(int id)
    {
        var country = await dbContext.Countries.FindAsync(id);
        
        dbContext.Countries.Remove(country);
        await dbContext.SaveChangesAsync();
    }
    
    public async Task<bool> CountryExistsAsync(int id)
    {
        return await dbContext.Countries.AnyAsync(e => e.CountryId == id);
    }   
    public async Task<bool> CountryExistsAsync(string name)
    {
        return await dbContext.Countries.AnyAsync(e => e.Name == name);
    }
}