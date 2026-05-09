using System.ComponentModel.DataAnnotations;

namespace HotelBookingAPI.DTOs.CancellationDTOs
{
    public class CalculateCancellationChargesResponseDTO
    {
        /*
        [Required(ErrorMessage = "ReservationID is required.")]
        public int ReservationID { get; set; }
        [Required(ErrorMessage = "RoomsCancelled list cannot be empty.")]
        [MinLength(1, ErrorMessage = "At least one room must be cancelled.")]
        public List<int> RoomsCancelled { get; set; }
        */
        public decimal TotalCost { get; set; }
        public decimal CancellationCharge { get; set; }
        public decimal CancellationPercentage { get; set; }
        public string PolicyDescription { get; set; }
        public bool Status { get; set; }
        public string Message { get; set; }
    }
}
