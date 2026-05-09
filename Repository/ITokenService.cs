using HotelBookingAPI.DTOs.JwtRefreshToken;

namespace HotelBookingAPI.Repository
{
    public interface ITokenService
    {
        string GenerateAccessToken(UserJwtModel user);
        string GenerateRefreshToken();
        DateTime GetRefreshTokenExpiry();

    }
}
