using HotelBookingAPI.DTOs.CancellationDTOs;

namespace HotelBookingAPI.Repository
{
    public interface ICancellationRepository
    {
        Task<CancellationPoliciesResponseDTO> GetCancellationPoliciesAsync();
        Task<CalculateCancellationChargesResponseDTO> CalculateCancellationChargesAsync(CalculateCancellationChargesRequestDTO request);
        Task<CreateCancellationResponseDTO> CreateCancellationRequestAsync(CreateCancellationRequestDTO request);
        Task<AllCancellationsResponseDTO> GetAllCancellationsAsync(AllCancellationsRequestDTO request);
        Task<ReviewCancellationResponseDTO> ReviewCancellationRequestAsync(ReviewCancellationRequestDTO request);
        Task<CancellationForRefundResponseDTO> GetCancellationsForRefundAsync();
        Task<ProcessRefundResponseDTO> ProcessRefundAsync(ProcessRefundRequestDTO request);
        Task<UpdateRefundStatusResponseDTO> UpdateRefundStatusAsync(UpdateRefundStatusRequestDTO request);

    }
}
