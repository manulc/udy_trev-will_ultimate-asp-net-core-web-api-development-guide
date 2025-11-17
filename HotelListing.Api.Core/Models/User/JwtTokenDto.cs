using System.ComponentModel.DataAnnotations;

namespace HotelListing.Api.Core.Models.User;

public class JwtTokenDto
{
    [Required]
    public string UserId { get; set; }

    [Required]
    public string Token { get; set; }

    [Required]
    public string RefreshToken { get; set; }
}