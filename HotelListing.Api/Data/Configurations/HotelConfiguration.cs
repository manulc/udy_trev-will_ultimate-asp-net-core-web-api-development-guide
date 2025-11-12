using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HotelListing.Api.Data.Configurations;

// Clase de configuración de Db Context para le entidad "Hotel".
public class HotelConfiguration : IEntityTypeConfiguration<Hotel>
{
    // En este caso, implementamos este método de la interfaz "IEntityTypeConfiguration<>" para crear unos datos
    // de prueba en la tabla asociada a la entidad "Hotel" de la base de datos.
    public void Configure(EntityTypeBuilder<Hotel> builder)
    {
        builder.HasData(
            new { Id = 1, Name = "Sandals Resort and Spa", Address = "Negril", Rating = 4.5, CountryId = 1 },
            new { Id = 2, Name = "Comfort Suites", Address = "George Town", Rating = 4.3, CountryId = 3 },
            new { Id = 3, Name = "Grand Palldium", Address = "nassua", Rating = 4.0, CountryId = 2 }
        );
    }
}