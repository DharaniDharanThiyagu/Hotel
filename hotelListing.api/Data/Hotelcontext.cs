using Microsoft.EntityFrameworkCore;

namespace hotelListing.api.Data
{
    public class Hotelcontext(DbContextOptions<Hotelcontext> options) : DbContext(options)
    {
        public DbSet<Hotel> Hotels { get; set; }
        public DbSet<Country> Countries { get; set; }
    }
}
 