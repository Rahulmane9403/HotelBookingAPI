using HotelBookingAPI.DTOs.AmenityDTOs;

namespace HotelBookingAPI.Repository
{
    public interface IRoomAmenityRepository
    {
        Task<List<AmenityResponseDTO>> FetchRoomAmenitiesByRoomTypeIdAsync(int roomTypeId);
        Task<List<FetchRoomAmenityResponseDTO>> FetchRoomTypesByAmenityIdAsync(int amenityId);

        Task<RoomAmenityResponseDTO> AddRoomAmenityAsync(RoomAmenityDTO input);

        Task<RoomAmenityResponseDTO> DeleteRoomAmenityAsync(RoomAmenityDTO input);

        Task<RoomAmenityResponseDTO> BulkInsertRoomAmenitiesAsync(RoomAmenitiesBulkInsertUpdateDTO input);

        Task<RoomAmenityResponseDTO> BulkUpdateRoomAmenitiesAsync(RoomAmenitiesBulkInsertUpdateDTO input);

        Task<RoomAmenityResponseDTO> DeleteAllRoomAmenitiesByRoomTypeIDAsync(int roomTypeId);

        Task<RoomAmenityResponseDTO> DeleteAllRoomAmenitiesByAmenityIDAsync(int amenityId);


    }
}
