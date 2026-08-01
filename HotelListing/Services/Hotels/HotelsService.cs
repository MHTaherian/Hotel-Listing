using HotelListing.Data;
using HotelListing.DTOs.Hotel;
using HotelListing.DTOs.Hotel;
using Microsoft.EntityFrameworkCore;

namespace HotelListing.Services.Hotels;

public class HotelsService(HotelListingDbContext dbContext) : IHotelsService
{
    public async Task<IEnumerable<GetHotelDto>> GetHotelsAsync()
    {
        var hotels = await dbContext.Hotels.Include(h => h.Country)
            .Select(h => new GetHotelDto(h.Id, h.Name, h.Address, h.Rating, h.CountryId, h.Country!.Name))
            .ToListAsync();
        return hotels;
    }

    public async Task<GetHotelDto?> GetHotelAsync(int id)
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
            .Include(h => h.Country)
            .Select(h => new GetHotelDto(
                h.Id, h.Name, h.Address, h.Rating, h.CountryId, h.Country!.Name))
            .FirstOrDefaultAsync(h => h.Id == id);
        return hotel;
    }

    public async Task<GetHotelDto> CreateHotelAsync(CreateHotelDto createDto)
    {
        var hotel = new Hotel
        {
            Name = createDto.Name,
            Address = createDto.Address,
            Rating = createDto.Rating,
            CountryId = createDto.CountryId
        };
        dbContext.Hotels.Add(hotel);
        await dbContext.SaveChangesAsync();

        var resultDto = new GetHotelDto(hotel.Id, hotel.Name, hotel.Address, hotel.Rating, hotel.CountryId,
            string.Empty);
        return resultDto;
    }

    public async Task UpdateHotelAsync(int id, UpdateHotelDto updateDto)
    {
        var hotel = await dbContext.Hotels.FindAsync(id);

        hotel.Update(updateDto);

        dbContext.Entry(hotel).State = EntityState.Modified;

        dbContext.Hotels.Update(hotel);

        await dbContext.SaveChangesAsync();
    }

    public async Task DeleteHotelAsync(int id)
    {
        var hotel = await dbContext.Hotels.Where(h => h.Id == id).ExecuteDeleteAsync();
    }

    public async Task<bool> HotelExistsAsync(int id)
    {
        return await dbContext.Hotels.AnyAsync(e => e.Id == id);
    }

    public async Task<bool> HotelExistsAsync(string name)
    {
        return await dbContext.Hotels.AnyAsync(e => e.Name == name);
    }
}