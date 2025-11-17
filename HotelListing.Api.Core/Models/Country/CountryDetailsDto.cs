using HotelListing.Api.Core.Models.Hotel;

namespace HotelListing.Api.Core.Models.Country;

public class CountryDetailsDto : BaseCountryDto
{
    public int Id { get; set; }
    public List<HotelDto> Hotels { get; set; }
}