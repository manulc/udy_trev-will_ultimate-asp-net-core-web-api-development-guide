namespace HotelListing.Api.Core.Models.Common;

public class PageResultDto<T>
{
    public int TotalCount { get; set; }
    public int PageNumber { get; set; }
    public int RecordsNumber { get; set; }
    public List<T> Items { get; set; }
}