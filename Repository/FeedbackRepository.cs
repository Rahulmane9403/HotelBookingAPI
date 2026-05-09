using System.Data;
using HotelBookingAPI.Connection;
using HotelBookingAPI.DTOs.FeedbackDTOs;
using Microsoft.Data.SqlClient;

namespace HotelBookingAPI.Repository
{
    public class FeedbackRepository: IFeedbackRepository
    {
        private readonly SqlConnectionFactory _connectionFactory;

        public FeedbackRepository(SqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<List<FeedbackRequestDTO>> GetAllFeedbacksAsync()
        {
            var feedbackList = new List<FeedbackRequestDTO>();

            using var connection = _connectionFactory.CreateConnection();
            using var command = new SqlCommand("spGetAllFeedbacks", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                feedbackList.Add(new FeedbackRequestDTO
                {
                    FeedbackID = reader.GetInt32(reader.GetOrdinal("FeedbackID")),
                    ReservationID = reader.GetInt32(reader.GetOrdinal("ReservationID")),
                    GuestID = reader.GetInt32(reader.GetOrdinal("GuestID")),
                    Rating = reader.GetInt32(reader.GetOrdinal("Rating")),
                    //Comment = reader.GetString(reader.GetOrdinal("Comment")),
                    Comment = reader.IsDBNull(reader.GetOrdinal("Comment")) ? string.Empty : reader.GetString(reader.GetOrdinal("Comment")),
                    FeedbackDate = reader.GetDateTime(reader.GetOrdinal("FeedbackDate")),
                    //RoomID = reader.GetInt32(reader.GetOrdinal("RoomID")),
                    RoomID = reader.IsDBNull(reader.GetOrdinal("RoomID")) ? 0 : reader.GetInt32(reader.GetOrdinal("RoomID"))
                    

                });
            }

            return feedbackList;
        }


        public async Task<FeedbackResponseDTO> AddFeedbackAsync(FeedbackRequestDTO request)
        {
            var response = new FeedbackResponseDTO();
            using var connection = _connectionFactory.CreateConnection();
            using var command = new SqlCommand("spAddFeedback", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.AddWithValue("@ReservationID", request.ReservationID);
            command.Parameters.AddWithValue("@GuestID", request.GuestID);
            command.Parameters.AddWithValue("@Rating", request.Rating);
            command.Parameters.AddWithValue("@Comment", request.Comment);
            command.Parameters.AddWithValue("@FeedbackDate", request.FeedbackDate);
            command.Parameters.AddWithValue("@RoomID", request.RoomID);

            var statusParam = new SqlParameter("@Status", SqlDbType.Bit) { Direction = ParameterDirection.Output };
            var messageParam = new SqlParameter("@Message", SqlDbType.NVarChar, 255) { Direction = ParameterDirection.Output };
            command.Parameters.Add(statusParam);
            command.Parameters.Add(messageParam);

            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();

            response.Status = (bool)statusParam.Value;
            response.Message = messageParam.Value as string;
            return response;
        }
    }
}
