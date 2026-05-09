using System.ComponentModel.DataAnnotations;

namespace HotelBookingAPI.DTOs.AmenityDTOs
{
    public class RoomAmenitiesBulkInsertUpdateDTO
    {
        [Required]
        public int RoomTypeID { get; set; }
        [Required]
        public List<int> AmenityIDs { get; set; }
    }
}
