using HotelListing.Api.Data.Configurations;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace HotelListing.Api.Data;

/*
    Nota: Como hemos configurado Identity Core para usar este "Db Context" para el almacenamiento de los datos, ahora tenemos que
    heredar de la clase base o padre "IdentityDbContext", indicando la entidad Usuario que usaremos (en este caso, la entidad "ApiUser"), para
    que se creen las tablas correspondientes de Identity Core en la base de datos (para ello, hay que crear un nuevo archivo de migraciones y
    aplicarlo a la base de datos).
*/
//public class HotelListingDbContext : DbContext // Antes de usar Identity Core.
public class HotelListingDbContext : IdentityDbContext<ApiUser> // Con Identity Core.
{
    public HotelListingDbContext(DbContextOptions options) : base(options)
    {

    }

    // Propiedad para indicar a EF que cree una tabla en la base de datos con nombre "Hotels" a partir de la entidad "Hotel".
    public DbSet<Hotel> Hotels { get; set; }

    // Propiedad para indicar a EF que cree una tabla en la base de datos con nombre "Countries" a partir de la entidad "Country".
    public DbSet<Country> Countries { get; set; }

    // Sobrescribimos este método de la clase base o padre "DbContext" para insertar algunos datos de prueba en las tablas
    // de la base de datos.
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Nota: Cuando este método crece y se hace grande, es útil encapsular las configuraciones de Db Context en distintas
        // clases de configuración (ver direcotio "Configuration") en vez de ponerlas todas aquí.

        // Aplicamos nuestra configuración de Db Context para la entidad "IdentityRole" (Roles de Identity Core).
        modelBuilder.ApplyConfiguration(new RoleConfiguration());

        // Aplicamos nuestra configuración de Db Context para la entidad "Country".
        modelBuilder.ApplyConfiguration(new CountryConfiguration());

        // Se comenta porque ahora esta configuración se encuentra implementada en la clase "CountryConfiguration" y se aplica
        // en la sentencia anterior.
        /*modelBuilder.Entity<Country>().HasData(
            new Country { Id = 1, Name = "Jamaica", ShortName = "JM" },
            new Country { Id = 2, Name = "Bahamas", ShortName = "BS" },
            new Country { Id = 3, Name = "Cayman Island", ShortName = "CI" }
        );*/

        // Aplicamos nuestra configuración de Db Context para la entidad "Hotel".
        modelBuilder.ApplyConfiguration(new HotelConfiguration());

        // Se comenta porque ahora esta configuración se encuentra implementada en la clase "HotelConfiguration" y se aplica
        // en la sentencia anterior.
        /*modelBuilder.Entity<Hotel>().HasData(
            new { Id = 1, Name = "Sandals Resort and Spa", Address = "Negril", Rating = 4.5, CountryId = 1 },
            new { Id = 2, Name = "Comfort Suites", Address = "George Town", Rating = 4.3, CountryId = 3 },
            new { Id = 3, Name = "Grand Palldium", Address = "nassua", Rating = 4.0, CountryId = 2 }
        );*/
    }
}

// Creamos una factoría de DbContext's para poder hacer Scaffolfing (Ingeniera Inversa) correctamente al tener nuestro
// DbContext en este proyecto y estar separado del proyecto donde están los controladores de la API (HotelListing.Api).
public class HotelListingDbContextFactory : IDesignTimeDbContextFactory<HotelListingDbContext>
{
    public HotelListingDbContext CreateDbContext(string[] args)
    {
        IConfiguration configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json")
            .Build();

        string connectionString = configuration.GetConnectionString("HotelListingDbConnectionString");
        DbContextOptionsBuilder dbContextOptionsBuilder = new DbContextOptionsBuilder<HotelListingDbContext>();
        dbContextOptionsBuilder.UseSqlServer(connectionString);

        return new HotelListingDbContext(dbContextOptionsBuilder.Options);
    }
}