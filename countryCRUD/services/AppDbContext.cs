using countryCRUD.models;
using Microsoft.EntityFrameworkCore;

namespace countryCRUD.services
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Country> Countries { get; set; }
        public DbSet<Donation> Donations { get; set; }
    }
}
