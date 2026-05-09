using HotelBookingAPI.DTOs.FeedbackDTOs;

namespace HotelBookingAPI.Repository
{
    public interface IFeedbackRepository
    {
        Task<List<FeedbackRequestDTO>> GetAllFeedbacksAsync();
        Task<FeedbackResponseDTO> AddFeedbackAsync(FeedbackRequestDTO request);
    }
}
