namespace hotelListing.api.Data.DTO
{
    public class CountryDto
    {
        public int CountryId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string ShortName { get; set; } = string.Empty;

        public ICollection<HotelDto> Hotels { get; set; }
            = new List<HotelDto>();
    }
}
