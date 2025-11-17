using HotelListing.Api.Core.Models.Hotel;
using HotelListing.Api.Data;

namespace HotelListing.Api.Core.Contracts;

// Contrato con métodos de servicio específicos para el recurso "Hotel".
public interface IHotelService : IGenericService<Hotel>
{
    Task<HotelDto> CreateAsync(RequestHotelDto createHotelDto);
    Task UpdateAsync(int id, RequestHotelDto updateHotelDto);
}