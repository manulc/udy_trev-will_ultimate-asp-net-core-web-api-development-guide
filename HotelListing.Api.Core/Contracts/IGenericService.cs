using HotelListing.Api.Core.Models.Common;

namespace HotelListing.Api.Core.Contracts;

// Contrato con métodos de servicio comúnes para todos los recursos.
// Interfaz que define un tipo genérico T que representa un recurso de la aplicación.
public interface IGenericService<T> where T : class
{
    Task<TResult> GetByIdAsync<TResult>(int id);
    Task<List<TResult>> GetAllAsync<TResult>();
    Task<PageResultDto<TResult>> GetAllAsync<TResult>(QueryParametersDto queryParametersDto); // Paginación.
    Task<TResult> CreateAsync<TSource, TResult>(TSource source);
    Task UpdateAsync<TSource>(int id, TSource source);
    Task DeleteByIdAsync(int id);
}