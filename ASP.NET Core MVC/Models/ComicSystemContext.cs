using Microsoft.EntityFrameworkCore;

namespace ASP.NET_Core_MVC.Models
{
    public class ComicSystemContext : DbContext
    {
        public ComicSystemContext(DbContextOptions<ComicSystemContext> options) : base(options)
        {
        }

        public DbSet<Customers> Customers { get; set; }
        public DbSet<ComicBook> ComicBooks { get; set; }
        public DbSet<Rentals> Rentals { get; set; }
        public DbSet<RentalDetails> RentalDetails { get; set; }
    }
}
