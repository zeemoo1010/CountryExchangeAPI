using CountryExchangeAPI.Entity;
using Microsoft.EntityFrameworkCore;

namespace CountryExchangeAPI.Context
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Country> Countries { get; set; }
    }
}
