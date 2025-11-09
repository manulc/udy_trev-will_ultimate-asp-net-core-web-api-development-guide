using HotelListing.Api.Contracts;
using HotelListing.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace HotelListing.Api.Repositories;

public class CountriesRepository : GenericRepository<Country>, ICountriesRepository
{
    private readonly HotelListingDbContext _context;

    public CountriesRepository(HotelListingDbContext context) : base(context) => _context = context;

    public Task<Country> GetDetailsById(int id) =>
        _context.Countries.Include(c => c.Hotels).FirstOrDefaultAsync(c => c.Id == id);
}