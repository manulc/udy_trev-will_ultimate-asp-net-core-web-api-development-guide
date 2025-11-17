using HotelListing.Api.Core.Models.Country;
using HotelListing.Api.Data;

namespace HotelListing.Api.Core.Contracts;

// Contrato con métodos de servicio específicos para el recurso "Country".
public interface ICountryService : IGenericService<Country>
{
    Task<CountryDetailsDto> GetDetailsById(int id);
}