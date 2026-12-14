
using hotelListing.api.Contract;
using hotelListing.api.Data.DTO;
using hotelListing.api.Results;
using Microsoft.AspNetCore.Mvc;

namespace hotelListing.api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HotelsController(
        IHotelsService hotelsService) : ControllerBase
    {
        private readonly IHotelsService _hotelsService = hotelsService;

        // GET: api/Hotels
        [HttpGet]
        public async Task<IActionResult> GetHotels(
            CancellationToken cancellationToken)
        {
            var result = await _hotelsService.GetHotelsAsync(
                cancellationToken);

            return HandleResult(result);
        }

        // GET: api/Hotels/{id}
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetHotelById(
            int id,
            CancellationToken cancellationToken)
        {
            var result = await _hotelsService.GetHotelByIdAsync(
                id,
                cancellationToken);

            return HandleResult(result);
        }

        // POST: api/Hotels
        [HttpPost]
        public async Task<IActionResult> CreateHotel(
            [FromBody] AddHotelDto dto,
            CancellationToken cancellationToken)
        {
            var result = await _hotelsService.CreateHotelAsync(
                dto,
                cancellationToken);

            return result.Match<IActionResult>(
                onSuccess: value =>
                    CreatedAtAction(
                        nameof(GetHotelById),
                        new { id = value.Id },
                        value),

                onFailure: errors => HandleFailure(errors)
            );
        }

        // PUT: api/Hotels/{id}
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateHotel(
            int id,
            [FromBody] UpdateHotelDto dto,
            CancellationToken cancellationToken)
        {
            var result = await _hotelsService.UpdateHotelAsync(
                id,
                dto,
                cancellationToken);

            return HandleResult(result);
        }

        // DELETE: api/Hotels/{id}
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteHotel(
            int id,
            CancellationToken cancellationToken)
        {
            var result = await _hotelsService.DeleteHotelAsync(
                id,
                cancellationToken);

            return result.Match<IActionResult>(
                onSuccess: _ => NoContent(),
                onFailure: errors => HandleFailure(errors)
            );
        }

        private IActionResult HandleResult<T>(Result<T> result)
        {
            return result.Match<IActionResult>(
                onSuccess: value => Ok(value),
                onFailure: errors => HandleFailure(errors)
            );
        }

        private IActionResult HandleFailure(Error[] errors)
        {
            if (errors.Any(e => e.Code == "HOTEL_NOT_FOUND"))
            {
                return NotFound(errors);
            }

            return BadRequest(errors);
        }
    }
}
