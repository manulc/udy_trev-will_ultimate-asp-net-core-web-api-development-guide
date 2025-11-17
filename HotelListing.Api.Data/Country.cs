namespace HotelListing.Api.Data;

public class Country
{
    // Nota: Si llamamos a la propiedad que representa la clave primaria "Id" o "<nombre_clase>Id" ("CountryId" en este caso),
    // marcar la propiedad con el Atributo o Decorador "Key" es opcional porque son los nombres por defecto que utiliza EF
    // para localizar la propiedad de la clave primaria. En cualquier otro caso, si es necesario usar dicho Atributo o Decorador.
    public int Id { get; set; }
    public string Name { get; set; }
    public string ShortName { get; set; }

    // Relación uno a muchos entre la entidad "Country" (uno) y la entidad "Hotel" (muchos).
    // Nota: Para que se cree la clave foránea de la relación, basta con crear al menos una propiedad de navegavilidad (en esta clase entidad
    // o en la clase entidad del otro lado de la relación). Si se crea en ámbas clases entidad de la relación, entonces la relación es bidireccional.
    
    // Propiedad de navegabilidad 1 -> N.
    public List<Hotel> Hotels { get; set; }
}