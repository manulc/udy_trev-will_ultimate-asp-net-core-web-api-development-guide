using HotelListing.Api.Models.Hotel;

namespace HotelListing.Api.Models.Country;

public class CountryDetailsDto : BaseCountryDto
{
    public int Id { get; set; }
    public IEnumerable<HotelDto> Hotels { get; set; }
}