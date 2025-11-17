using System.ComponentModel.DataAnnotations;

namespace HotelListing.Api.Core.Models.Hotel;

// Esta clase no se puede instanciar, solo heredar.
public abstract class BaseHotelDto
{
    // Nota: Aunque esta clase es heredada por clases DTO de salida de datos, es decir, de respuestas Http, este Atributo o Decorador de Validación
    // (en general, todos los Atributos o Decoreades de Validación) no afecta a esas clases. Solo afecta a las clases DTO de entrada de datos, es
    // decir, peticiones Http.
    [Required] // Atributo o Decorador de Validación que valida que este campo o propiedad sea obligatorio.
    public string Name { get; set; }

    [Required]
    public string Address { get; set; }

    // Opcional.
    public double? Rating { get; set; }

    [Required]
    [Range(1, int.MaxValue)] // Atributo o Decorador de Validación que valida que los valores de este campo o propiedad estén dentro del rango indicado.
    public int? CountryId { get; set; } // Nota: Hacemos esta propiedad nulable para que se establezca por defecto en null en vez de en 0 si no se pasa y así pueda saltar la validación "Required".
}