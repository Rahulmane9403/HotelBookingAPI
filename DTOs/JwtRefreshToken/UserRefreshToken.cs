namespace HotelBookingAPI.DTOs.JwtRefreshToken
{
    public class UserRefreshToken
    {
        public int RefreshTokenID { get; set; }
        public int UserID { get; set; }
        public string RefreshToken { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }
        public bool IsRevoked { get; set; }
    }
}
