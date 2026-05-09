using HotelBookingAPI.DTOs.AmenityDTOs;

namespace HotelBookingAPI.Repository
{
    public interface IAmenityRepository
    {
        Task<AmenityFetchResultDTO> FetchAmenitiesAsync(bool? isActive);
        Task<AmenityDetailsDTO> FetchAmenityByIdAsync(int amenityId);
        Task<AmenityInsertResponseDTO> AddAmenityAsync(AmenityInsertDTO amenity);

        Task<AmenityUpdateResponseDTO> UpdateAmenityAsync(AmenityUpdateDTO amenity);
        Task<AmenityDeleteResponseDTO> DeleteAmenityAsync(int amenityId);
        Task<AmenityBulkOperationResultDTO> BulkInsertAmenitiesAsync(List<AmenityInsertDTO> amenities);
        Task<AmenityBulkOperationResultDTO> BulkUpdateAmenitiesAsync(List<AmenityUpdateDTO> amenities);
        Task<AmenityBulkOperationResultDTO> BulkUpdateAmenityStatusAsync(List<AmenityStatusDTO> amenityStatuses);


    }
}
