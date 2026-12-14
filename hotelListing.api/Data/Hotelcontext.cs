
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace hotelListing.api.Data
{
    public class Hotelcontext(
        DbContextOptions<Hotelcontext> options)
        : IdentityDbContext<ApplicationUser, ApplicationRole, string>(options)
    {
        public DbSet<Hotel> Hotels { get; set; }

        public DbSet<Country> Countries { get; set; }
    }
}
