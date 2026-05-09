namespace HotelBookingAPI.DTOs.JwtRefreshToken
{
    public class RefreshTokenResultDTO
    {
        public int UserId { get; set; }
        public bool IsSuccess { get; set; }
        public string? ErrorMessage { get; set; }

    }
}
