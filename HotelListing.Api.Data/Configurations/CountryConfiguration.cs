using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HotelListing.Api.Data.Configurations;

// Clase de configuración de Db Context para le entidad "Country".
public class CountryConfiguration : IEntityTypeConfiguration<Country>
{
    // En este caso, implementamos este método de la interfaz "IEntityTypeConfiguration<>" para crear unos datos
    // de prueba en la tabla asociada a la entidad "Country" de la base de datos.
    public void Configure(EntityTypeBuilder<Country> builder)
    {
        builder.HasData(
            new Country { Id = 1, Name = "Jamaica", ShortName = "JM" },
            new Country { Id = 2, Name = "Bahamas", ShortName = "BS" },
            new Country { Id = 3, Name = "Cayman Island", ShortName = "CI" }
        );
    }
}