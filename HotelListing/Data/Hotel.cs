using System.ComponentModel.DataAnnotations;
using HotelListing.DTOs.Hotel;

namespace HotelListing.Data;

public class Hotel
{
    public int Id { get; set; }
    public required string Name { get; set; }
    
    public required string Address { get; set; }
    
    public double Rating { get; set; }
    public int CountryId { get; set; }
    public Country? Country { get; set; }

    public void Update(UpdateHotelDto data)
    {
        Name = data.Name;
        Address = data.Address;
        Rating = data.Rating;
        CountryId = data.CountryId;
    }
}