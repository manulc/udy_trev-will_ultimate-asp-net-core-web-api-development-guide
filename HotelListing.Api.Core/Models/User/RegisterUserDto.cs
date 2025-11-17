using System.ComponentModel.DataAnnotations;

namespace HotelListing.Api.Core.Models.User;

public class RegisterUserDto
{
    [Required]
    public string FirstName { get; set; }

    [Required]
    public string LastName { get; set; }

    [Required]
    [EmailAddress]
    public string Email { get; set; }

    [Required]
    [StringLength(15, MinimumLength = 6, ErrorMessage = "Your password is limited to {2} to {1}")]
    public string Password { get; set; }
}