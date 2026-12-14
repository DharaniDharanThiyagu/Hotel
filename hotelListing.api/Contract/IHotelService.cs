using hotelListing.api.Data.DTO;
using hotelListing.api.Results;

namespace hotelListing.api.Contract
{
    public interface IHotelsService
    {
        Task<Result<List<HotelDto>>> GetHotelsAsync(
            CancellationToken cancellationToken);

        Task<Result<HotelDto>> GetHotelByIdAsync(
            int id,
            CancellationToken cancellationToken);

        Task<Result<HotelDto>> CreateHotelAsync(
            AddHotelDto dto,
            CancellationToken cancellationToken);

        Task<Result<UpdateHotelDto>> UpdateHotelAsync(
            int id,
            UpdateHotelDto dto,
            CancellationToken cancellationToken);

        Task<Result<bool>> DeleteHotelAsync(
            int id,
            CancellationToken cancellationToken);
    }
}
