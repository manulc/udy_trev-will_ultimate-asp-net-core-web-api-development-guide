using System.ComponentModel.DataAnnotations;

namespace HotelListing.Api.Core.Models.User;

public class LoginUserDto
{
    [Required]
    [EmailAddress]
    public string Email { get; set; }

    [Required]
    public string Password { get; set; }
}