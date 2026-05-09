using HotelBookingAPI.DTOs.HotelSearchDTOs;

namespace HotelBookingAPI.Repository
{
    public interface IHotelSearchRepository
    {
        Task<List<RoomSearchDTO>> SearchByAvailabilityAsync(DateTime checkInDate, DateTime checkOutDate);
        Task<List<RoomSearchDTO>> SearchByPriceRangeAsync(decimal minPrice, decimal maxPrice);
        Task<List<RoomSearchDTO>> SearchByRoomTypeAsync(string roomTypeName);
        Task<List<RoomSearchDTO>> SearchByViewTypeAsync(string viewType);

        Task<List<RoomSearchDTO>> SearchByAmenitiesAsync(string amenityName);
        Task<List<RoomSearchDTO>> SearchRoomsByRoomTypeIDAsync(int roomTypeID);
        Task<RoomDetailsWithAmenitiesSearchDTO> GetRoomDetailsWithAmenitiesByRoomIDAsync(int roomID);
        Task<List<AmenitySearchDTO>> GetRoomAmenitiesByRoomIDAsync(int roomID);
        Task<List<RoomSearchDTO>> SearchByMinRatingAsync(float minRating);
        Task<List<RoomSearchDTO>> SearchCustomCombinationAsync(CustomHotelSearchCriteriaDTO criteria);


    }
}
