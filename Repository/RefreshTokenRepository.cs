using System.Data;
using HotelBookingAPI.Connection;
using HotelBookingAPI.DTOs.JwtRefreshToken;
using Microsoft.Data.SqlClient;

namespace HotelBookingAPI.Repository
{ 
    public class RefreshTokenRepository : IRefreshTokenRepository
        {
            private readonly SqlConnectionFactory _connectionFactory;

            public RefreshTokenRepository(SqlConnectionFactory connectionFactory)
            {
                _connectionFactory = connectionFactory;
            }

            // 🔹 INSERT (Login)
            public async Task InsertRefreshTokenAsync(int userId, string refreshToken, DateTime expiresAt)
            {
                using var connection = _connectionFactory.CreateConnection();
                using var command = new SqlCommand("spManageRefreshToken", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.AddWithValue("@Action", "INSERT");
                command.Parameters.AddWithValue("@UserID", userId);
                command.Parameters.AddWithValue("@RefreshToken", refreshToken);
                command.Parameters.AddWithValue("@ExpiresAt", expiresAt);

                await connection.OpenAsync();
                await command.ExecuteNonQueryAsync();
            }

            // 🔹 GET (Refresh API)
            public async Task<UserRefreshToken?> GetByRefreshTokenAsync(string refreshToken)
            {
                using var connection = _connectionFactory.CreateConnection();
                using var command = new SqlCommand("spManageRefreshToken", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.AddWithValue("@Action", "GET");
                command.Parameters.AddWithValue("@RefreshToken", refreshToken);

                await connection.OpenAsync();
                using var reader = await command.ExecuteReaderAsync();

                if (!reader.Read())
                    return null;

                return new UserRefreshToken
                {
                    RefreshTokenID = reader.GetInt32(reader.GetOrdinal("RefreshTokenID")),
                    UserID = reader.GetInt32(reader.GetOrdinal("UserID")),
                    RefreshToken = reader.GetString(reader.GetOrdinal("RefreshToken")),
                    ExpiresAt = reader.GetDateTime(reader.GetOrdinal("ExpiresAt")),
                    IsRevoked = reader.GetBoolean(reader.GetOrdinal("IsRevoked"))
                };
            }

            // 🔹 REVOKE (Logout)
            public async Task RevokeRefreshTokenAsync(string refreshToken)
            {
                using var connection = _connectionFactory.CreateConnection();
                using var command = new SqlCommand("spManageRefreshToken", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.AddWithValue("@Action", "REVOKE");
                command.Parameters.AddWithValue("@RefreshToken", refreshToken);

                await connection.OpenAsync();
                await command.ExecuteNonQueryAsync();
            }

            // 🔹 ROTATE (Refresh Token Rotation)
            public async Task RotateRefreshTokenAsync(int oldRefreshTokenId, string newRefreshToken)
            {
                using var connection = _connectionFactory.CreateConnection();
                using var command = new SqlCommand("spManageRefreshToken", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.AddWithValue("@Action", "ROTATE");
                command.Parameters.AddWithValue("@OldRefreshTokenID", oldRefreshTokenId);
                command.Parameters.AddWithValue("@NewRefreshToken", newRefreshToken);

                await connection.OpenAsync();
                await command.ExecuteNonQueryAsync();
            }
        }
    }

