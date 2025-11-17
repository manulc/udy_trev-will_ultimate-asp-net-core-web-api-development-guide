using HotelListing.Api.Core.Models.User;
using Microsoft.AspNetCore.Identity;

namespace HotelListing.Api.Core.Contracts;

public interface IAuthManagerService
{
    Task<IEnumerable<IdentityError>> Register(RegisterUserDto registerUserDto);
    Task<JwtTokenDto> Login(LoginUserDto loginUserDto);
    Task<JwtTokenDto> GenerateNewToken(JwtTokenDto jwtTokenDto);
}