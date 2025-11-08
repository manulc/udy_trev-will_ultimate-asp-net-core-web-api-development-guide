using Microsoft.EntityFrameworkCore;

namespace HotelListing.Api.Data;

public class HotelListingDbContext : DbContext
{
    public HotelListingDbContext(DbContextOptions options) : base(options)
    {

    }
    
    // Propiedad para indicar a EF que cree una tabla en la base de datos con nombre "Hotels" a partir del modelo o entidad "Hotel".
    public DbSet<Hotel> Hotels { get; set; }

    // Propiedad para indicar a EF que cree una tabla en la base de datos con nombre "Countries" a partir del modelo o entidad "Country".
    public DbSet<Country> Countries { get; set; }

    // Sobrescribimos este método de la clase base o padre "DbContext" para insertar algunos datos de prueba en las tablas
    // de la base de datos.
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Country>().HasData(
            new Country { Id = 1, Name = "Jamaica", ShortName = "JM" },
            new Country { Id = 2, Name = "Bahamas", ShortName = "BS" },
            new Country { Id = 3, Name = "Cayman Island", ShortName = "CI" }
        );

        modelBuilder.Entity<Hotel>().HasData(
            new { Id = 1, Name = "Sandals Resort and Spa", Address = "Negril", Rating = 4.5, CountryId = 1 },
            new { Id = 2, Name = "Comfort Suites", Address = "George Town", Rating = 4.3, CountryId = 3 },
            new { Id = 3, Name = "Grand Palldium", Address = "nassua", Rating = 4.0, CountryId = 2 }
        );
    }
}