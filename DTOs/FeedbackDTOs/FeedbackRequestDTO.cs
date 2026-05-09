namespace HotelBookingAPI.DTOs.FeedbackDTOs
{
    public class FeedbackRequestDTO
    {
        public int FeedbackID { get; set; }
        public int ReservationID { get; set; }
        public int GuestID { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; }
        public DateTime FeedbackDate { get; set; }
        public int RoomID { get; set; }
    }
}
