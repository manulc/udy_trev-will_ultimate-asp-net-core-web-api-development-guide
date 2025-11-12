using Microsoft.AspNetCore.Identity;

namespace HotelListing.Api.Data;

// "IdentityUser" es un modelo de Usuario predefinido de Identity Core que viene con una serie de propiedades de usuario predefinidas.
// Podemos crear uno personalizado extendiendo de él para agregar nuevas propiedades de usuario.
public class ApiUser : IdentityUser
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
}