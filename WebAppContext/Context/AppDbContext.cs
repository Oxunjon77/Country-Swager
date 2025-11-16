using Microsoft.EntityFrameworkCore;
using System.Runtime.CompilerServices;
using WebAppContext.Model;

namespace WebAppContext.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }
        public DbSet<Country> countries { get; set; }
        public DbSet<Region> regions { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.Entity<Country>().
                HasMany(r => r.Regions).
                WithOne(p=>p.Country).HasForeignKey(p=>p.CountryId);
        }
    }
}
