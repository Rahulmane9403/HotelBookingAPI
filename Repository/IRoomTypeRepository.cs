using HotelBookingAPI.DTOs.RoomDTOs;

namespace HotelBookingAPI.Repository
{
    public interface IRoomTypeRepository
    {
        Task<List<RoomTypeDTO>> RetrieveAllRoomTypesAsync(bool? IsActive);
        Task<RoomTypeDTO> RetrieveRoomTypeByIdAsync(int RoomTypeID);
        Task<CreateRoomTypeResponseDTO> CreateRoomType(CreateRoomTypeDTO request);
        Task<UpdateRoomTypeResponseDTO> UpdateRoomType(UpdateRoomTypeDTO request);
        Task<DeleteRoomTypeResponseDTO> DeleteRoomType(int RoomTypeID);
        Task<(bool Success, string Message)> ToggleRoomTypeActiveAsync(int RoomTypeID, bool IsActive);

    }
}
