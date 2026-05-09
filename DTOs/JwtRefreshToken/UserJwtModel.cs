namespace HotelBookingAPI.DTOs.JwtRefreshToken
{
    public class UserJwtModel
    {
        public int UserID { get; set; }
        public string Email { get; set; } = string.Empty;
        public int RoleID { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
