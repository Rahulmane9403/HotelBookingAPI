using HotelBookingAPI.DTOs.JwtRefreshToken;

namespace HotelBookingAPI.Repository
{
    public interface IRefreshTokenRepository
    {
        Task InsertRefreshTokenAsync(int userId, string refreshToken, DateTime expiresAt);

        Task<UserRefreshToken?> GetByRefreshTokenAsync(string refreshToken);

        Task RevokeRefreshTokenAsync(string refreshToken);

        Task RotateRefreshTokenAsync(int oldRefreshTokenId, string newRefreshToken);
    }
}
