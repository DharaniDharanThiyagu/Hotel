
using AutoMapper;
using AutoMapper.QueryableExtensions;
using hotelListing.api.Contract;
using hotelListing.api.Data;
using hotelListing.api.Data.DTO;
using hotelListing.api.Results;
using Microsoft.EntityFrameworkCore;

namespace hotelListing.api.Services
{
    public class CountryService : ICountriesService
    {
        private readonly Hotelcontext _hotelcontext;
        private readonly IMapper _mapper;

        public CountryService(
            Hotelcontext hotelcontext,
            IMapper mapper)
        {
            _hotelcontext = hotelcontext;
            _mapper = mapper;
        }

        // GET: api/country
        public async Task<Result<List<CountryDto>>> GetCountriesAsync(
            CancellationToken cancellationToken)
        {
            var countries = await _hotelcontext.Countries
                .AsNoTracking()
                .ProjectTo<CountryDto>(_mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken);

            return Result<List<CountryDto>>.Success(countries);
        }

        // GET: api/country/{id}
        public async Task<Result<CountryDto>> GetCountryByIdAsync(
            int id,
            CancellationToken cancellationToken)
        {
            if (id <= 0)
            {
                return Result<CountryDto>.BadRequest(
                    CountryErrors.InvalidCountryId);
            }

            var country = await _hotelcontext.Countries
                .AsNoTracking()
                .Where(c => c.CountryId == id)
                .ProjectTo<CountryDto>(
                    _mapper.ConfigurationProvider)
                .FirstOrDefaultAsync(cancellationToken);

            if (country == null)
            {
                return Result<CountryDto>.NotFound(
                    CountryErrors.CountryNotFound);
            }

            return Result<CountryDto>.Success(country);
        }

        // POST: api/country
        public async Task<Result<CountryDto>> CreateCountryAsync(
            AddCountryDto country,
            CancellationToken cancellationToken)
        {
            if (country == null)
            {
                return Result<CountryDto>.BadRequest(
                    CountryErrors.InvalidCountryName);
            }

            if (string.IsNullOrWhiteSpace(country.Name))
            {
                return Result<CountryDto>.BadRequest(
                    CountryErrors.InvalidCountryName);
            }

            // DTO -> Entity
            var newCountry = _mapper.Map<Country>(country);

            // Add entity
            await _hotelcontext.Countries.AddAsync(
                newCountry,
                cancellationToken);

            // Save changes
            await _hotelcontext.SaveChangesAsync(
                cancellationToken);

            // Entity -> DTO
            var countryDto = _mapper.Map<CountryDto>(newCountry);

            return Result<CountryDto>.Success(countryDto);
        }

        // PUT: api/country/{id}
        public async Task<Result<UpdateCountryDto>> UpdateCountryAsync(
            int id,
            UpdateCountryDto country,
            CancellationToken cancellationToken)
        {
            if (id <= 0)
            {
                return Result<UpdateCountryDto>.BadRequest(
                    CountryErrors.InvalidCountryId);
            }

            if (country == null ||
                string.IsNullOrWhiteSpace(country.Name))
            {
                return Result<UpdateCountryDto>.BadRequest(
                    CountryErrors.InvalidCountryName);
            }

            // Find existing country
            var existingCountry = await _hotelcontext.Countries
                .FirstOrDefaultAsync(
                    c => c.CountryId == id,
                    cancellationToken);

            if (existingCountry == null)
            {
                return Result<UpdateCountryDto>.NotFound(
                    CountryErrors.CountryNotFound);
            }

            // Update entity properties
            existingCountry.Name = country.Name;
            existingCountry.ShortName = country.ShortName;

            // Save changes
            await _hotelcontext.SaveChangesAsync(
                cancellationToken);

            // Return updated DTO
            var updatedCountry = new UpdateCountryDto
            {
                Name = existingCountry.Name,
                ShortName = existingCountry.ShortName
            };

            return Result<UpdateCountryDto>.Success(updatedCountry);
        }
    }
}
