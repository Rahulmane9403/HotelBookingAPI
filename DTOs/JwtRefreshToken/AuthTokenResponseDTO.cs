namespace HotelBookingAPI.DTOs.JwtRefreshToken
{
    public class AuthTokenResponseDTO
    {
        public string AccessToken { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
    }
}
