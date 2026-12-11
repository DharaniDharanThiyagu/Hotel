using hotelListing.api.Contract;
using hotelListing.api.Data;
using hotelListing.api.Data.DTO;
using Microsoft.AspNetCore.Mvc;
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

        // GET: All Hotels
        public async Task<ActionResult<List<HotelDto>>> GetHotelsAsync(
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
                    CountryName = h.Country!.Name
                })
                .ToListAsync(cancellationToken);

            return new OkObjectResult(hotels);
        }

        // GET: Hotel By ID
        public async Task<ActionResult<HotelDto>> GetHotelByIdAsync(
            int id,
            CancellationToken cancellationToken)
        {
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
                    CountryName = h.Country!.Name
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (hotel == null)
                return new NotFoundResult();

            return new OkObjectResult(hotel);
        }

        // POST: Create Hotel
        public async Task<ActionResult<HotelDto>> CreateHotelAsync(
            AddHotelDto dto,
            CancellationToken cancellationToken)
        {
            var countryExists = await _hotelcontext.Countries
                .AnyAsync(c => c.CountryId == dto.CountryId,
                    cancellationToken);

            if (!countryExists)
                return new BadRequestObjectResult("Invalid CountryId");

            var hotel = new Hotel
            {
                Name = dto.Name,
                Address = dto.Address,
                Rating = dto.Rating,
                CountryId = dto.CountryId
            };

            _hotelcontext.Hotels.Add(hotel);

            await _hotelcontext.SaveChangesAsync(cancellationToken);

            var countryName = await _hotelcontext.Countries
                .Where(c => c.CountryId == hotel.CountryId)
                .Select(c => c.Name)
                .FirstAsync(cancellationToken);

            var response = new HotelDto
            {
                Id = hotel.Id,
                Name = hotel.Name,
                Address = hotel.Address,
                Rating = hotel.Rating,
                CountryId = hotel.CountryId,
                CountryName = countryName
            };

            return new CreatedAtActionResult(
                "GetHotelById",
                "Hotels",
                new { id = hotel.Id },
                response
            );
        }

        // PUT: Update Hotel
        public async Task<ActionResult> UpdateHotelAsync(
            int id,
            UpdateHotelDto dto,
            CancellationToken cancellationToken)
        {
            var existingHotel = await _hotelcontext.Hotels
                .FirstOrDefaultAsync(h => h.Id == id, cancellationToken);

            if (existingHotel == null)
                return new NotFoundResult();

            var countryExists = await _hotelcontext.Countries
                .AnyAsync(c => c.CountryId == dto.CountryId,
                    cancellationToken);

            if (!countryExists)
                return new BadRequestObjectResult("Invalid CountryId");

            existingHotel.Name = dto.Name;
            existingHotel.Address = dto.Address;
            existingHotel.Rating = dto.Rating;
            existingHotel.CountryId = dto.CountryId;

            await _hotelcontext.SaveChangesAsync(cancellationToken);

            return new NoContentResult();
        }

        // DELETE: Delete Hotel
        public async Task<ActionResult> DeleteHotelAsync(
            int id,
            CancellationToken cancellationToken)
        {
            var existingHotel = await _hotelcontext.Hotels
                .FirstOrDefaultAsync(h => h.Id == id, cancellationToken);

            if (existingHotel == null)
                return new NotFoundResult();

            _hotelcontext.Hotels.Remove(existingHotel);

            await _hotelcontext.SaveChangesAsync(cancellationToken);

            return new NoContentResult();
        }

        internal async Task GetHotelByIdAsync(AddHotelDto dto, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}