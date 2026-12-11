using System.ComponentModel.DataAnnotations;

namespace hotelListing.api.Data.DTO
{
    public class UpdateCountryDto
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(10)]
        public string ShortName { get; set; } = string.Empty;
    }
}
