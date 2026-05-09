using HotelBookingAPI.DTOs.JwtRefreshToken;
using HotelBookingAPI.DTOs.UserDTOs;

namespace HotelBookingAPI.Repository
{
    public interface IUserRepository
    {
        Task<CreateUserResponseDTO> AddUserAsync(CreateUserDTO user);
        Task<UserRoleResponseDTO> AssignRoleToUserAsync(UserRoleDTO userRole);
        Task<List<UserResponseDTO>> ListAllUsersAsync(bool? isActive);
        Task<UserResponseDTO> GetUserByIdAsync(int userId);
        Task<UpdateUserResponseDTO> UpdateUserAsync(UpdateUserDTO user);
        Task<DeleteUserResponseDTO> DeleteUserAsync(int userId);
        //Task<LoginUserResponseDTO> LoginUserAsync(LoginUserDTO login, IConfiguration config);
        Task<(bool Success, string Message)> ToggleUserActiveAsync(int userId, bool isActive);

        Task<LoginUserResponseDTO> LoginUserAsync(LoginUserDTO login);

        Task<RefreshTokenResultDTO> RefreshTokenAsync(string refreshToken,string newRefreshToken,DateTime newExpiryDate);

        Task InsertRefreshTokenAsync(int userId,string refreshToken,DateTime expiresAt);
        Task<bool> LogoutAsync(string refreshToken);


    }
}
