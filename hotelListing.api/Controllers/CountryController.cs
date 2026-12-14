
using hotelListing.api.Contract;
using hotelListing.api.Data.DTO;
using hotelListing.api.Results;
using Microsoft.AspNetCore.Mvc;

namespace hotelListing.api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CountryController(
        ICountriesService countriesService) : ControllerBase
    {
        private readonly ICountriesService _countriesService =
            countriesService;

        // GET: api/country
        [HttpGet]
        public async Task<IActionResult> GetCountries(
            CancellationToken cancellationToken)
        {
            var result = await _countriesService.GetCountriesAsync(
                cancellationToken);

            return HandleResult(result);
        }

        // GET: api/country/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCountryById(
            int id,
            CancellationToken cancellationToken)
        {
            var result = await _countriesService.GetCountryByIdAsync(
                id,
                cancellationToken);

            return HandleResult(result);
        }

        // POST: api/country
        [HttpPost]
        public async Task<IActionResult> CreateCountry(
            [FromBody] AddCountryDto country,
            CancellationToken cancellationToken)
        {
            var result = await _countriesService.CreateCountryAsync(
                country,
                cancellationToken);

            return result.Match<IActionResult>(
                onSuccess: value =>
                    CreatedAtAction(
                        nameof(GetCountryById),
                        new { id = value.CountryId },
                        value),

                onFailure: errors => HandleFailure(errors)
            );
        }

        // PUT: api/country/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCountry(
            int id,
            [FromBody] UpdateCountryDto country,
            CancellationToken cancellationToken)
        {
            var result = await _countriesService.UpdateCountryAsync(
                id,
                country,
                cancellationToken);

            return HandleResult(result);
        }

        // Common Result Handler
        private IActionResult HandleResult<T>(Result<T> result)
        {
            return result.Match<IActionResult>(
                onSuccess: value => Ok(value),
                onFailure: errors => HandleFailure(errors)
            );
        }

        // Convert errors into HTTP responses
        private IActionResult HandleFailure(Error[] errors)
        {
            if (errors.Any(e => e.Code == "COUNTRY_NOT_FOUND"))
            {
                return NotFound(errors);
            }

            if (errors.Any(e => e.Code == "COUNTRY_ALREADY_EXISTS"))
            {
                return Conflict(errors);
            }

            return BadRequest(errors);
        }
    }
}
 