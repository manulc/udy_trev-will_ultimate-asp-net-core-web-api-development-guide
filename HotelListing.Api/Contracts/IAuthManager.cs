using HotelListing.Api.Models.User;
using Microsoft.AspNetCore.Identity;

namespace HotelListing.Api.Contracts;

public interface IAuthManager
{
    Task<IEnumerable<IdentityError>> Register(RegisterUserDto registerUserDto);
    Task<JwtTokenDto> Login(LoginUserDto loginUserDto);
    Task<JwtTokenDto> GenerateNewToken(JwtTokenDto jwtTokenDto);
}