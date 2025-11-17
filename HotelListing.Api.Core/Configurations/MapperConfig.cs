using AutoMapper;
using HotelListing.Api.Data;
using HotelListing.Api.Core.Models.Country;
using HotelListing.Api.Core.Models.Hotel;
using HotelListing.Api.Core.Models.User;

namespace HotelListing.Api.Core.Configurations;

public class MapperConfig : Profile
{
    public MapperConfig()
    {
        CreateMap<RequestCountryDto, Country>(); // Mapea en dirección RequestCountryDto -> Country.
            //.Reverse(); // Agrega mapeo en la dirección inversa, es decir, Country -> RequestCountryDto. No es necesario para nuestra aplicación.
        CreateMap<Country, CountryDto>(); // Mapea en dirección Country -> CountryDto.
        CreateMap<Country, CountryDetailsDto>(); // Mapea en dirección Country -> CountryDetailsDto.

        CreateMap<Hotel, HotelDto>(); // Mapea en dirección Hotel -> HotelDto.
        CreateMap<RequestHotelDto, Hotel>(); // Mapea en dirección RequestHotelDto -> Hotel.

        CreateMap<RegisterUserDto, ApiUser>(); // Mapea en dirección RegisterUserDto -> ApiUser.
    }
}