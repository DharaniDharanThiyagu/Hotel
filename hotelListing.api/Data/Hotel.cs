
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelListing.api.Data
{
    public class Hotel
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(250)]
        public string Address { get; set; } = string.Empty;

        [Range(0, 5)]
        public double Rating { get; set; }

        // Foreign Key
        [ForeignKey(nameof(Country))]
        public int CountryId { get; set; }

        // Navigation Property
        public Country Country { get; set; }
    }
}