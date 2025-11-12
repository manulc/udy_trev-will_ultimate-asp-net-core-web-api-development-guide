using System.Linq.Expressions;

namespace HotelListing.Api.Contracts;

// Contrato con métodos de repositorio comúnes para todas las entidades.
// Interfaz que define un tipo genérico T que representa una clase o tipo de dato.
public interface IGenericRepository<T> where T : class
{
    Task<T> GetByIdAsync(int id);
    Task<List<T>> GetAllAsync();
    Task<T> CreateAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(T entity);
    Task<bool> AnyAsync(Expression<Func<T, bool>> predicate);
}