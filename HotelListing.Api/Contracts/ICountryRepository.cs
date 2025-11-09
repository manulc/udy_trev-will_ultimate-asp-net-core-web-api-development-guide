using HotelListing.Api.Data;

namespace HotelListing.Api.Contracts;

// Contrato con métodos de repositorio específicos para la entidad "Country".
public interface ICountryRepository : IGenericRepository<Country>
{
    Task<Country> GetDetailsById(int id);
}