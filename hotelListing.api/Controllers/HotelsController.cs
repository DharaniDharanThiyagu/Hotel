
using hotelListing.api.Contract;
using hotelListing.api.Data;
using hotelListing.api.Data.DTO;
using hotelListing.api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace hotelListing.api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HotelsController : ControllerBase
    {
        private readonly HotelsService _hotelcontext;
        private readonly ILogger<HotelsController> _logger;

        public HotelsController(
            HotelsService hotelcontext,
            ILogger<HotelsController> logger)
        {
            _hotelcontext = hotelcontext;
            _logger = logger;
        }

        // GET: api/Hotels
        [HttpGet]
        public async Task<ActionResult<ActionResult<HotelDto>>> Get(CancellationToken cancellationToken)
        {
            try
            {
                var hotels = await _hotelcontext.GetHotelsAsync(cancellationToken);
                return Ok(hotels);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving hotels from the database");
                return StatusCode(StatusCodes.Status500InternalServerError, "Error retrieving data from the database");
            }
        }

        // GET: api/Hotels/1
        [HttpGet("{id:int}")]
        public async Task<ActionResult<HotelDto>> Get(int id,CancellationToken cancellationToken)
        {
            try
            {
                var hotel = await _hotelcontext.GetHotelByIdAsync(id, cancellationToken);

                if (hotel == null)
                    return NotFound();

                return Ok(hotel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error retrieving hotel with ID {id} from the database");
                return StatusCode(StatusCodes.Status500InternalServerError, "Error retrieving data from the database");
            }
        }

        // POST: api/Hotels
        [HttpPost]
        [HttpPost]
        public async Task<ActionResult<HotelDto>> Post(
    [FromBody] AddHotelDto dto,
    CancellationToken cancellationToken)
        {
            try
            {
                var result = await _hotelcontext.CreateHotelAsync(
                    dto, cancellationToken);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating a new hotel in the database");
                return StatusCode(StatusCodes.Status500InternalServerError, "Error creating a new hotel in the database");

            }
        }

        // PUT: api/Hotels/1
        [HttpPut("{id:int}")]
        public async Task<ActionResult> Put(
            int id,
            [FromBody] UpdateHotelDto dto,
            CancellationToken cancellationToken)

        {
            try
            {
                var result = await _hotelcontext.UpdateHotelAsync(id, dto, cancellationToken);

                return NoContent();
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, $"Error updating hotel with ID {id} in the database");
                return StatusCode(StatusCodes.Status500InternalServerError, "Error updating hotel in the database");
            }
        }

        // DELETE: api/Hotels/1
        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _hotelcontext.DeleteHotelAsync(id, cancellationToken);


                return NoContent();
            }
                        catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting hotel with ID {id} from the database");
                return StatusCode(StatusCodes.Status500InternalServerError, "Error deleting hotel from the database");
        }
            }
    }
}
