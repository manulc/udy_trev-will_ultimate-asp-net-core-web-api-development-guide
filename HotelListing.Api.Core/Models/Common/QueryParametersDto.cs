namespace HotelListing.Api.Core.Models.Common;

public class QueryParametersDto
{
    public int PageSize { get; set; } = 15;
    public int PageNumber { get; set; } // Por defecto se inicializa en 0.
}