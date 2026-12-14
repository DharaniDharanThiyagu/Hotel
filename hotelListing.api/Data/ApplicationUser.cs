
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace hotelListing.api.Data
{
    public class ApplicationUser : IdentityUser
    {
        [Required]
        [MaxLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string LastName { get; set; } = string.Empty;
    }

    public class ApplicationRole : IdentityRole
    {
        [MaxLength(250)]
        public string? Description { get; set; }
    }
}
