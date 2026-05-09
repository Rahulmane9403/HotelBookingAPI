using System.Data;
using System.Security.Cryptography;
using System.Text;
using HotelBookingAPI.Connection;
using HotelBookingAPI.DTOs.JwtRefreshToken;
using HotelBookingAPI.DTOs.UserDTOs;
using HotelBookingAPI.Extensions;
using HotelBookingAPI.Helper;
using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;

namespace HotelBookingAPI.Repository
{
    public class UserRepository: IUserRepository
    {
        private readonly SqlConnectionFactory _connectionFactory;
        public UserRepository(SqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }
        //1.password hash change 1 method
        public async Task<CreateUserResponseDTO> AddUserAsync(CreateUserDTO user)
        {
            CreateUserResponseDTO createUserResponseDTO = new CreateUserResponseDTO();
            using var connection = _connectionFactory.CreateConnection();
            using var command = new SqlCommand("spAddUser", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            string hashedPassword = PasswordHelper.HashPassword(user.Password);
            command.Parameters.AddWithValue("@Name", user.Name);
            command.Parameters.AddWithValue("@Email", user.Email);
            // Convert password to hash here 
            command.Parameters.AddWithValue("@PasswordHash", hashedPassword);
            command.Parameters.AddWithValue("@CreatedBy", "System");
            var userIdParam = new SqlParameter("@UserID", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };
            var errorMessageParam = new SqlParameter("@ErrorMessage", SqlDbType.NVarChar, 255)
            {
                Direction = ParameterDirection.Output
            };
            command.Parameters.Add(userIdParam);
            command.Parameters.Add(errorMessageParam);
            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();
            var UserId = (int)userIdParam.Value;
            if (UserId != -1)
            {
                createUserResponseDTO.UserId = UserId;
                createUserResponseDTO.IsCreated = true;
                createUserResponseDTO.Message = "User Created Successfully";
                return createUserResponseDTO;
            }
            var message = errorMessageParam.Value?.ToString();
            createUserResponseDTO.IsCreated = false;
            createUserResponseDTO.Message = message ?? "An unknown error occurred while creating the user.";
            return createUserResponseDTO;
        }
        public async Task<UserRoleResponseDTO> AssignRoleToUserAsync(UserRoleDTO userRole)
        {
            UserRoleResponseDTO userRoleResponseDTO = new UserRoleResponseDTO();
            using var connection = _connectionFactory.CreateConnection();
            using var command = new SqlCommand("spAssignUserRole", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.AddWithValue("@UserID", userRole.UserID);
            command.Parameters.AddWithValue("@RoleID", userRole.RoleID);
            var errorMessageParam = new SqlParameter("@ErrorMessage", SqlDbType.NVarChar, 255)
            {
                Direction = ParameterDirection.Output
            };
            command.Parameters.Add(errorMessageParam);
            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();
            var message = errorMessageParam.Value?.ToString();
            if (!string.IsNullOrEmpty(message))
            {
                userRoleResponseDTO.Message = message;
                userRoleResponseDTO.IsAssigned = false;
            }
            else
            {
                userRoleResponseDTO.Message = "User Role Assigned";
                userRoleResponseDTO.IsAssigned = true;
            }
            return userRoleResponseDTO;
        }
        public async Task<List<UserResponseDTO>> ListAllUsersAsync(bool? isActive)
        {
            using var connection = _connectionFactory.CreateConnection();
            using var command = new SqlCommand("spListAllUsers", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.AddWithValue("@IsActive", (object)isActive ?? DBNull.Value);
            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();
            var users = new List<UserResponseDTO>();
            while (reader.Read())
            {
                users.Add(new UserResponseDTO
                {
                    UserID = reader.GetInt32("UserID"),
                    //Name = reader.GetString("Name"),
                    Name = reader.IsDBNull(reader.GetOrdinal("Name"))? null: reader.GetString(reader.GetOrdinal("Name")),

                    Email = reader.GetString("Email"),
                    IsActive = reader.GetBoolean("IsActive"),
                    RoleID = reader.GetInt32("RoleID"),
                    LastLogin = reader.GetValueByColumn<DateTime?>("LastLogin"),
                });
            }
            return users;
        }
        public async Task<UserResponseDTO> GetUserByIdAsync(int userId)
        {
            using var connection = _connectionFactory.CreateConnection();
            using var command = new SqlCommand("spGetUserByID", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.AddWithValue("@UserID", userId);
            var errorMessageParam = new SqlParameter("@ErrorMessage", SqlDbType.NVarChar, 255) { Direction = ParameterDirection.Output };
            command.Parameters.Add(errorMessageParam);
            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();
            if (!reader.Read())
            {
                return null;
            }
            var user = new UserResponseDTO
            {
                UserID = reader.GetInt32("UserID"),
                Name = reader.GetString("Name"),
                Email = reader.GetString("Email"),
                IsActive = reader.GetBoolean("IsActive"),
                RoleID = reader.GetInt32("RoleID"),
                LastLogin = reader.GetValueByColumn<DateTime?>("LastLogin"),
            };
            return user;
        }

        //2
        public async Task<UpdateUserResponseDTO> UpdateUserAsync(UpdateUserDTO user)
        {
            UpdateUserResponseDTO updateUserResponseDTO = new UpdateUserResponseDTO()
            {
                UserId = user.UserID
            };
            using var connection = _connectionFactory.CreateConnection();
            using var command = new SqlCommand("spUpdateUserInformation", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.AddWithValue("@UserID", user.UserID);
            command.Parameters.AddWithValue("@Email", user.Email);
            command.Parameters.AddWithValue("@Name", user.Name);

            //command.Parameters.AddWithValue("@Password", user.Password);
            command.Parameters.AddWithValue("@ModifiedBy", "System");
            var errorMessageParam = new SqlParameter("@ErrorMessage", SqlDbType.NVarChar, 255)
            {
                Direction = ParameterDirection.Output
            };
            command.Parameters.Add(errorMessageParam);
            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();
            var message = errorMessageParam.Value?.ToString();
            if (string.IsNullOrEmpty(message))
            {
                updateUserResponseDTO.Message = "User Information Updated.";
                updateUserResponseDTO.IsUpdated = true;
            }
            else
            {
                updateUserResponseDTO.Message = message;
                updateUserResponseDTO.IsUpdated = false;
            }
            return updateUserResponseDTO;
        }
        public async Task<DeleteUserResponseDTO> DeleteUserAsync(int userId)
        {
            DeleteUserResponseDTO deleteUserResponseDTO = new DeleteUserResponseDTO();
            using var connection = _connectionFactory.CreateConnection();
            using var command = new SqlCommand("spToggleUserActive", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.AddWithValue("@UserID", userId);
            command.Parameters.AddWithValue("@IsActive", false);
            var errorMessageParam = new SqlParameter("@ErrorMessage", SqlDbType.NVarChar, 255)
            {
                Direction = ParameterDirection.Output
            };
            command.Parameters.Add(errorMessageParam);
            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();
            var message = errorMessageParam.Value?.ToString();
            if (!string.IsNullOrEmpty(message))
            {
                deleteUserResponseDTO.Message = message;
                deleteUserResponseDTO.IsDeleted = false;
            }
            else
            {
                deleteUserResponseDTO.Message = "User Deleted.";
                deleteUserResponseDTO.IsDeleted = true;
            }
            return deleteUserResponseDTO;
        }



        public async Task<LoginUserResponseDTO> LoginUserAsync(LoginUserDTO login)
        {
            var userLoginResponseDTO = new LoginUserResponseDTO();

            using var connection = _connectionFactory.CreateConnection();
            using var command = new SqlCommand("spLoginUser", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            // Input parameter
            command.Parameters.AddWithValue("@Email", login.Email);

            // Output parameters
            var userIdParam = new SqlParameter("@UserID", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };
            command.Parameters.Add(userIdParam);

            var errorMessageParam = new SqlParameter("@ErrorMessage", SqlDbType.NVarChar, 255)
            {
                Direction = ParameterDirection.Output
            };
            command.Parameters.Add(errorMessageParam);

            await connection.OpenAsync();

            // ✅ First execute SP to populate output params
            await command.ExecuteNonQueryAsync();

            var userId = userIdParam.Value != DBNull.Value ? Convert.ToInt32(userIdParam.Value) : 0;
            var errorMessage = errorMessageParam.Value?.ToString();

            if (userId > 0 && string.IsNullOrEmpty(errorMessage))
            {
                // ✅ Now fetch PasswordHash for this user
                using var pwCommand = new SqlCommand("SELECT PasswordHash FROM Users WHERE UserID = @UserID", connection);
                pwCommand.Parameters.AddWithValue("@UserID", userId);

                var storedHash = (string)await pwCommand.ExecuteScalarAsync();

                // ✅ Verify plain password against stored hash
                bool isValid = PasswordHelper.VerifyPassword(login.Password, storedHash);

                if (isValid)
                {
                    userLoginResponseDTO.UserId = userId;
                    userLoginResponseDTO.IsLogin = true;
                    userLoginResponseDTO.Message = "Login Successful";
                }
                else
                {
                    userLoginResponseDTO.UserId = 0;
                    userLoginResponseDTO.IsLogin = false;
                    userLoginResponseDTO.Message = "Invalid Credentials.";
                }
            }
            else
            {
                userLoginResponseDTO.UserId = 0;
                userLoginResponseDTO.IsLogin = false;
                userLoginResponseDTO.Message = errorMessage ?? "Invalid Credentials.";
            }

            return userLoginResponseDTO;
        }


        public static string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                foreach (var b in bytes)
                {
                    builder.Append(b.ToString("x2")); // hex format
                }
                return builder.ToString();
            }
        }

       


        public async Task<(bool Success, string Message)> ToggleUserActiveAsync(int userId, bool isActive)
        {
            using var connection = _connectionFactory.CreateConnection();
            using var command = new SqlCommand("spToggleUserActive", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.AddWithValue("@UserID", userId);
            command.Parameters.AddWithValue("@IsActive", isActive);
            var errorMessageParam = new SqlParameter("@ErrorMessage", SqlDbType.NVarChar, 255) { Direction = ParameterDirection.Output };
            command.Parameters.Add(errorMessageParam);
            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();
            var message = errorMessageParam.Value?.ToString();
            var success = string.IsNullOrEmpty(message);
            return (success, message);
        }

        public async Task<RefreshTokenResultDTO> RefreshTokenAsync(string refreshToken,string newRefreshToken,DateTime newExpiryDate)
        {
            var result = new RefreshTokenResultDTO();

            using var connection = _connectionFactory.CreateConnection();
            using var command = new SqlCommand("spRefreshUserToken", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            // 🔹 Input parameters
            command.Parameters.AddWithValue("@RefreshToken", refreshToken);
            command.Parameters.AddWithValue("@NewRefreshToken", newRefreshToken);
            command.Parameters.AddWithValue("@NewExpiresAt", newExpiryDate);

            // 🔹 Output parameters
            var userIdParam = new SqlParameter("@UserID", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };
            command.Parameters.Add(userIdParam);

            var errorMessageParam = new SqlParameter("@ErrorMessage", SqlDbType.NVarChar, 255)
            {
                Direction = ParameterDirection.Output
            };
            command.Parameters.Add(errorMessageParam);

            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();

            var userId = userIdParam.Value != DBNull.Value
                ? Convert.ToInt32(userIdParam.Value)
                : 0;

            var errorMessage = errorMessageParam.Value?.ToString();

            if (userId > 0 && string.IsNullOrEmpty(errorMessage))
            {
                result.UserId = userId;
                result.IsSuccess = true;
            }
            else
            {
                result.UserId = 0;
                result.IsSuccess = false;
                result.ErrorMessage = errorMessage ?? "Invalid refresh token.";
            }

            return result;
        }

        public async Task InsertRefreshTokenAsync(int userId,string refreshToken,DateTime expiresAt)
        {
            using var connection = _connectionFactory.CreateConnection();
            using var command = new SqlCommand(@"
        INSERT INTO UserRefreshTokens
        (UserID, RefreshToken, ExpiresAt, CreatedAt, IsRevoked)
        VALUES
        (@UserID, @RefreshToken, @ExpiresAt, GETUTCDATE(), 0)
    ", connection);

            command.Parameters.AddWithValue("@UserID", userId);
            command.Parameters.AddWithValue("@RefreshToken", refreshToken);
            command.Parameters.AddWithValue("@ExpiresAt", expiresAt);

            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();
        }

        public async Task<bool> LogoutAsync(string refreshToken)
        {
            using var connection = _connectionFactory.CreateConnection();
            using var command = new SqlCommand("spManageRefreshToken", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.AddWithValue("@Action", "LOGOUT");
            command.Parameters.AddWithValue("@RefreshToken", refreshToken);

            var errorMessageParam = new SqlParameter("@ErrorMessage", SqlDbType.NVarChar, 255)
            {
                Direction = ParameterDirection.Output
            };
            command.Parameters.Add(errorMessageParam);

            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();

            return string.IsNullOrEmpty(errorMessageParam.Value?.ToString());
        }



    }


}
