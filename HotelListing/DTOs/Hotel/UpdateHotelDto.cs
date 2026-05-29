using System.ComponentModel.DataAnnotations;

namespace HotelListing.DTOs.Hotel;

public class UpdateHotelDto : CreateHotelDto
{
    [Required]
    public int Id { get; set; }
}