using HotelBookingAPI.DTOs.BookingDTOs;

namespace HotelBookingAPI.Repository
{
    public interface IReservationRepository
    {
        Task<RoomCostsResponseDTO> CalculateRoomCostsAsync(RoomCostsDTO model);
        Task<CreateReservationResponseDTO> CreateReservationAsync(CreateReservationDTO reservation);
        Task<AddGuestsToReservationResponseDTO> AddGuestsToReservationAsync(AddGuestsToReservationDTO details);
        Task<ProcessPaymentResponseDTO> ProcessPaymentAsync(ProcessPaymentDTO payment);
        Task<UpdatePaymentStatusResponseDTO> UpdatePaymentStatusAsync(UpdatePaymentStatusDTO statusUpdate);

    }
}
