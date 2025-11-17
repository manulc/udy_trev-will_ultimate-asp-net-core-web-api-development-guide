using System.ComponentModel.DataAnnotations;

namespace HotelListing.Api.Core.Models.Country;

// Esta clase no se puede instanciar, solo heredar.
public abstract class BaseCountryDto
{
    // Nota: Aunque esta clase es heredada por clases DTO de salida de datos, es decir, de respuestas Http, este Atributo o Decorador de Validación
    // (en general, todos los Atributos o Decoreades de Validación) no afecta a esas clases. Solo afecta a las clases DTO de entrada de datos, es
    // decir, peticiones Http.
    [Required] // Atributo o Decorador de Validación que valida que este campo o propiedad sea obligatorio.
    public string Name { get; set; }
    
    public string ShortName { get; set; }
}