using hotelListing.api.Contract;
using hotelListing.api.Data;
using hotelListing.api.Data.DTO;
using hotelListing.api.Results;
using Microsoft.EntityFrameworkCore;

namespace hotelListing.api.Services
{
    public class HotelsService : IHotelsService
    {
        private readonly Hotelcontext _hotelcontext;

        public HotelsService(Hotelcontext hotelcontext)
        {
            _hotelcontext = hotelcontext;
        }

        // GET: api/Hotels
        public async Task<Result<List<HotelDto>>> GetHotelsAsync(
            CancellationToken cancellationToken)
        {
            var hotels = await _hotelcontext.Hotels
                .AsNoTracking()
                .Select(h => new HotelDto
                {
                    Id = h.Id,
                    Name = h.Name,
                    Address = h.Address,
                    Rating = h.Rating,
                    CountryId = h.CountryId,
                    CountryName = h.Country.Name
                })
                .ToListAsync(cancellationToken);

            return Result<List<HotelDto>>.Success(hotels);
        }

        // GET: api/Hotels/{id}
        public async Task<Result<HotelDto>> GetHotelByIdAsync(
            int id,
            CancellationToken cancellationToken)
        {
            if (id <= 0)
            {
                return Result<HotelDto>.BadRequest(
                    HotelErrors.InvalidHotelId);
            }

            var hotel = await _hotelcontext.Hotels
                .AsNoTracking()
                .Where(h => h.Id == id)
                .Select(h => new HotelDto
                {
                    Id = h.Id,
                    Name = h.Name,
                    Address = h.Address,
                    Rating = h.Rating,
                    CountryId = h.CountryId,
                    CountryName = h.Country.Name
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (hotel == null)
            {
                return Result<HotelDto>.NotFound(
                    HotelErrors.HotelNotFound);
            }

            return Result<HotelDto>.Success(hotel);
        }

        // POST: api/Hotels
        public async Task<Result<HotelDto>> CreateHotelAsync(
            AddHotelDto dto,
            CancellationToken cancellationToken)
        {
            if (dto == null ||
                string.IsNullOrWhiteSpace(dto.Name) ||
                string.IsNullOrWhiteSpace(dto.Address))
            {
                return Result<HotelDto>.BadRequest(
                    HotelErrors.InvalidHotelData);
            }

            var country = await _hotelcontext.Countries
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    c => c.CountryId == dto.CountryId,
                    cancellationToken);

            if (country == null)
            {
                return Result<HotelDto>.BadRequest(
                    HotelErrors.InvalidCountryId);
            }

            var hotel = new Hotel
            {
                Name = dto.Name,
                Address = dto.Address,
                Rating = dto.Rating,
                CountryId = dto.CountryId
            };

            await _hotelcontext.Hotels.AddAsync(
                hotel,
                cancellationToken);

            await _hotelcontext.SaveChangesAsync(
                cancellationToken);

            var response = new HotelDto
            {
                Id = hotel.Id,
                Name = hotel.Name,
                Address = hotel.Address,
                Rating = hotel.Rating,
                CountryId = hotel.CountryId,
                CountryName = country.Name
            };

            return Result<HotelDto>.Success(response);
        }

        // PUT: api/Hotels/{id}
        public async Task<Result<UpdateHotelDto>> UpdateHotelAsync(
            int id,
            UpdateHotelDto dto,
            CancellationToken cancellationToken)
        {
            if (id <= 0)
            {
                return Result<UpdateHotelDto>.BadRequest(
                    HotelErrors.InvalidHotelId);
            }

            if (dto == null ||
                string.IsNullOrWhiteSpace(dto.Name) ||
                string.IsNullOrWhiteSpace(dto.Address))
            {
                return Result<UpdateHotelDto>.BadRequest(
                    HotelErrors.InvalidHotelData);
            }

            var existingHotel = await _hotelcontext.Hotels
                .FirstOrDefaultAsync(
                    h => h.Id == id,
                    cancellationToken);

            if (existingHotel == null)
            {
                return Result<UpdateHotelDto>.NotFound(
                    HotelErrors.HotelNotFound);
            }

            var countryExists = await _hotelcontext.Countries
                .AnyAsync(
                    c => c.CountryId == dto.CountryId,
                    cancellationToken);

            if (!countryExists)
            {
                return Result<UpdateHotelDto>.BadRequest(
                    HotelErrors.InvalidCountryId);
            }

            existingHotel.Name = dto.Name;
            existingHotel.Address = dto.Address;
            existingHotel.Rating = dto.Rating;
            existingHotel.CountryId = dto.CountryId;

            await _hotelcontext.SaveChangesAsync(
                cancellationToken);

            var updatedHotel = new UpdateHotelDto
            {
                Name = existingHotel.Name,
                Address = existingHotel.Address,
                Rating = existingHotel.Rating,
                CountryId = existingHotel.CountryId
            };

            return Result<UpdateHotelDto>.Success(updatedHotel);
        }

        // DELETE: api/Hotels/{id}
        public async Task<Result<bool>> DeleteHotelAsync(
            int id,
            CancellationToken cancellationToken)
        {
            if (id <= 0)
            {
                return Result<bool>.BadRequest(
                    HotelErrors.InvalidHotelId);
            }

            var existingHotel = await _hotelcontext.Hotels
                .FirstOrDefaultAsync(
                    h => h.Id == id,
                    cancellationToken);

            if (existingHotel == null)
            {
                return Result<bool>.NotFound(
                    HotelErrors.HotelNotFound);
            }

            _hotelcontext.Hotels.Remove(existingHotel);

            await _hotelcontext.SaveChangesAsync(
                cancellationToken);

            return Result<bool>.Success(true);
        }
    }
}
