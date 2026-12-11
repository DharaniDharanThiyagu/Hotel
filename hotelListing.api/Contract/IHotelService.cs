using hotelListing.api.Data.DTO;
using Microsoft.AspNetCore.Mvc;

namespace hotelListing.api.Contract
{
    public interface IHotelsService
    {
        Task<ActionResult<List<HotelDto>>> GetHotelsAsync(
            CancellationToken cancellationToken);

        Task<ActionResult<HotelDto>> GetHotelByIdAsync(
            int id,
            CancellationToken cancellationToken);

        Task<ActionResult<HotelDto>> CreateHotelAsync(
            AddHotelDto dto,
            CancellationToken cancellationToken);

        Task<ActionResult> UpdateHotelAsync(
            int id,
            UpdateHotelDto dto,
            CancellationToken cancellationToken);

        Task<ActionResult> DeleteHotelAsync(
            int id,
            CancellationToken cancellationToken);
    }
}