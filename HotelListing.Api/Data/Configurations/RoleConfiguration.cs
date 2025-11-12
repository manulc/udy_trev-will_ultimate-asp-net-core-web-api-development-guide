using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HotelListing.Api.Data.Configurations;

// Clase de configuración de Db Context para le entidad "IdentityRole" (Roles de Identity Core).
public class RoleConfiguration : IEntityTypeConfiguration<IdentityRole>
{
    // En este caso, implementamos este método de la interfaz "IEntityTypeConfiguration<>" para crear unos Roles
    // de prueba en la tabla asociada a la entidad "IdentityRole" de la base de datos.
    public void Configure(EntityTypeBuilder<IdentityRole> builder)
    {
        builder.HasData(
            new IdentityRole { Name = "Administrator", NormalizedName = "ADMINISTRATOR" },
            new IdentityRole { Name = "User", NormalizedName = "USER" }
        );
    }
}