
using hotelListing.api.Data.DTO;
using hotelListing.api.Results;

namespace hotelListing.api.Contract
{
    public interface ICountriesService
    {
        // GET: api/country
        Task<Result<List<CountryDto>>> GetCountriesAsync(
            CancellationToken cancellationToken);

        // GET: api/country/{id}
        Task<Result<CountryDto>> GetCountryByIdAsync(
            int id,
            CancellationToken cancellationToken);

        // POST: api/country
        Task<Result<CountryDto>> CreateCountryAsync(
            AddCountryDto country,
            CancellationToken cancellationToken);

        // PUT: api/country/{id}
        Task<Result<UpdateCountryDto>> UpdateCountryAsync(
            int id,
            UpdateCountryDto country,
            CancellationToken cancellationToken);
    }
}
