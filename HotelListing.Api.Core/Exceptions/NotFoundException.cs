namespace HotelListing.Api.Core.Exceptions;

public class NotFoundException : ApplicationException
{
    public NotFoundException(string resourceName, object resourceId) :
        base($"{resourceName} with Id {resourceId} was not found")
    {
        
    }
}