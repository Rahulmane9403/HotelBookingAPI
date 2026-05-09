using HotelBookingAPI.DTOs.RoomDTOs;

namespace HotelBookingAPI.Repository
{
    public interface IRoomRepository
    {
        Task<CreateRoomResponseDTO> CreateRoomAsync(CreateRoomRequestDTO request);
        Task<UpdateRoomResponseDTO> UpdateRoomAsync(UpdateRoomRequestDTO request);
        Task<DeleteRoomResponseDTO> DeleteRoomAsync(int roomId);
        Task<RoomDetailsResponseDTO> GetRoomByIdAsync(int roomId);
        Task<List<RoomDetailsResponseDTO>> GetAllRoomsAsync(GetAllRoomsRequestDTO request);

        Task<(bool Success, string Message)> ToggleRoomActiveAsync(int roomId, bool IsActive);

    }
}
