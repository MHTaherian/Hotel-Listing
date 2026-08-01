using HotelListing.DTOs.Hotel;

namespace HotelListing.Services.Hotels;

public interface IHotelsService
{
    Task<IEnumerable<GetHotelDto>> GetHotelsAsync();
    Task<GetHotelDto?> GetHotelAsync(int id);
    Task<GetHotelDto> CreateHotelAsync(CreateHotelDto createDto);
    Task UpdateHotelAsync(int id, UpdateHotelDto updateDto);
    Task DeleteHotelAsync(int id);
    Task<bool> HotelExistsAsync(int id);
    Task<bool> HotelExistsAsync(string name);
}