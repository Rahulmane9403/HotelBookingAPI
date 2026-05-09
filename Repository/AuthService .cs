using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using HotelBookingAPI.DTOs.JwtRefreshToken;
using Microsoft.IdentityModel.Tokens;

namespace HotelBookingAPI.Repository
{
    public class AuthService:IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IConfiguration _configuration;
        private readonly ITokenService _tokenService;

        public AuthService(IUserRepository userRepository, IConfiguration configuration, ITokenService tokenService)
        {
            _userRepository = userRepository;
            _configuration = configuration;
            _tokenService = tokenService;
        }

        public async Task<AuthTokenResponseDTO> RefreshTokenAsync(string refreshToken)
        {
            // 1️⃣ Generate new refresh token
            var newRefreshToken = _tokenService.GenerateRefreshToken();

            // 2️⃣ Calculate expiry
            var newRefreshTokenExpiry = _tokenService.GetRefreshTokenExpiry();

            // 3️⃣ Validate old refresh token & rotate
            var dbResult = await _userRepository.RefreshTokenAsync(
                refreshToken,
                newRefreshToken,
                newRefreshTokenExpiry
            );

            if (!dbResult.IsSuccess)
                throw new SecurityTokenException(dbResult.ErrorMessage);

            // 4️⃣ Fetch user details
            var user = await _userRepository.GetUserByIdAsync(dbResult.UserId);

            if (user == null)
                throw new SecurityTokenException("User not found");

            // 5️⃣ Build JWT model
            var jwtUser = new UserJwtModel
            {
                UserID = user.UserID,
                Email = user.Email,
                RoleID = user.RoleID,
                Name = user.Email // replace if Name column exists
            };

            // 6️⃣ Generate new access token
            var accessToken = _tokenService.GenerateAccessToken(jwtUser);

            // 7️⃣ Return new tokens
            return new AuthTokenResponseDTO
            {
                AccessToken = accessToken,
                RefreshToken = newRefreshToken
            };
        }


        public async Task<AuthTokenResponseDTO> GenerateLoginTokensAsync(int userId)
        {
            // 1️⃣ Fetch user info needed for JWT
            var user = await _userRepository.GetUserByIdAsync(userId);

            if (user == null)
                throw new SecurityTokenException("User not found");

            // 2️⃣ Build JWT model
            var jwtUser = new UserJwtModel
            {
                UserID = user.UserID,
                Email = user.Email,
                RoleID = user.RoleID,
                Name = user.Email // or Name if available
            };

            // 3️⃣ Generate tokens
            var accessToken = _tokenService.GenerateAccessToken(jwtUser);
            var refreshToken = _tokenService.GenerateRefreshToken();
            var refreshExpiry = _tokenService.GetRefreshTokenExpiry();

            // 4️⃣ Save refresh token
            await _userRepository.InsertRefreshTokenAsync(
                userId,
                refreshToken,
                refreshExpiry
            );

            // 5️⃣ Return
            return new AuthTokenResponseDTO
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken
            };
        }


        public async Task LogoutAsync(string refreshToken)
        {
            var success = await _userRepository.LogoutAsync(refreshToken);

            if (!success)
            {
                throw new SecurityTokenException("Invalid refresh token.");
            }
        }






    }
}
