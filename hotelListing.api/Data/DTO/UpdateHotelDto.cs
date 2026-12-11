using System.ComponentModel.DataAnnotations;

namespace hotelListing.api.Data.DTO
{
    public class UpdateHotelDto
    {
        [Required]
        public string Name { get; set; }

        [Required]
        public string Address { get; set; }

        [Range(0, 5)]
        public double Rating { get; set; }

        [Required]
        public int CountryId { get; set; }
    }
}
