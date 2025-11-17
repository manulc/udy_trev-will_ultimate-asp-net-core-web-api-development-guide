using System.ComponentModel.DataAnnotations;

namespace HotelListing.Api.Data;

public class Hotel
{
    // Nota: Si llamamos a la propiedad que representa la clave primaria "Id" o "<nombre_clase>Id" ("CountryId" en este caso),
    // marcar la propiedad con el Atributo o Decorador "Key" es opcional porque son los nombres por defecto que utiliza EF
    // para localizar la propiedad de la clave primaria. En cualquier otro caso, si es necesario usar dicho Atributo o Decorador.
    [Key]
    public int Id { get; set; }

    public string Name { get; set; }
    public string Address { get; set; }
    public double Rating { get; set; }

    // Relación uno a muchos entre la entidad "Country" (uno) y la entidad "Hotel" (muchos).
    // Nota: Para que se cree la clave foránea de la relación, basta con crear al menos una propiedad de navegavilidad (en esta clase entidad
    // o en la clase entidad del otro lado de la relación). Si se crea en ámbas clases entidad de la relación, entonces la relación es bidireccional.

    // Propiedad de navegabilidad N -> 1.
    public Country Country { get; set; }
    
    // Opcional. Si no creamos esta propiedad, EF creará por defecto de forma automática un campo en la tabla de la base de datos para la clave foránea
    // con nombre "CountryId" de tipo nulable y sin restricción "onDelete: ReferentialAction.Cascade". Sin embargo, si la creamos nosotros, podemos decidir
    // si queremos ese campo nulable o no nulable indicando o no indicando en el tipo de la propiedad el caracter de nulabilidad '?'. 
    //[ForeignKey(nameof(CountryId))] // Atributo opcional porque EF por defecto toma como nombre del campo de la clave foránea "<nombre_clase_modelo><nombre_prop_clave_primaria>".
    public int CountryId { get; set; }
}