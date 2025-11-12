using System.Linq.Expressions;
using HotelListing.Api.Contracts;
using HotelListing.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace HotelListing.Api.Repositories;

public class GenericRepository<T> : IGenericRepository<T> where T : class
{
    private readonly HotelListingDbContext _context;

    public GenericRepository(HotelListingDbContext context) => _context = context;

    public async Task<T> CreateAsync(T entity)
    {
        await _context.AddAsync(entity);
        await _context.SaveChangesAsync();

        return entity;
    }

    public Task DeleteAsync(T entity)
    {
        _context.Set<T>().Remove(entity);
        return _context.SaveChangesAsync();
    }

    // Si no es necesario obtener la entidad de la base de datos, la consulta SQL que genera el método "Any" y "AnyAsync" de EF
    // es la más adecuada ya que no realiza un "SELECT".
    public Task<bool> AnyAsync(Expression<Func<T, bool>> predicate) => _context.Set<T>().AnyAsync(predicate);

    public Task<List<T>> GetAllAsync() => _context.Set<T>().ToListAsync();

    public Task<T> GetByIdAsync(int id) => _context.Set<T>().FindAsync(id).AsTask();

    public Task UpdateAsync(T entity)
    {
        _context.Update(entity);
        return _context.SaveChangesAsync();
    }
}