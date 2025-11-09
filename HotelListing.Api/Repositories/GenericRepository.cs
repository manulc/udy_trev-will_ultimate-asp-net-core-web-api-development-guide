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

    public async Task<bool> ExistsAsync(int id) => await GetByIdAsync(id) is not null; // "is not null" es equivalente a "!= null".

    public Task<List<T>> GetAllAsync() => _context.Set<T>().ToListAsync();

    public Task<T> GetByIdAsync(int id) => _context.Set<T>().FindAsync(id).AsTask();

    public Task UpdateAsync(T entity)
    {
        _context.Update(entity);
        return _context.SaveChangesAsync();
    }
}