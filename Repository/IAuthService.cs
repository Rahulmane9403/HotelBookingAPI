using HotelBookingAPI.DTOs.JwtRefreshToken;

namespace HotelBookingAPI.Repository
{
    public interface IAuthService
    {
        Task<AuthTokenResponseDTO> RefreshTokenAsync(string refreshToken);
        Task<AuthTokenResponseDTO> GenerateLoginTokensAsync(int userId);
        Task LogoutAsync(string refreshToken);



    }
}
