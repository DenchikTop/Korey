using Microsoft.EntityFrameworkCore;
using TourismKorea.Models;

namespace TourismKorea.Models
{
    public class TourismContext : DbContext
    {
        public TourismContext(DbContextOptions<TourismContext> options) : base(options) { }

        public DbSet<Tour> Tours { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Client> Clients { get; set; }
        public DbSet<TourismSpot> TourismSpots { get; set; }

        // Убрать OnModelCreating полностью или оставить только индексы
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Только индексы, без связей
            modelBuilder.Entity<Tour>()
                .HasIndex(t => t.Category);

            modelBuilder.Entity<Tour>()
                .HasIndex(t => t.IsPopular);

            modelBuilder.Entity<Client>()
                .HasIndex(c => c.Email)
                .IsUnique();

            modelBuilder.Entity<Booking>()
                .HasIndex(b => b.Email);

            modelBuilder.Entity<Booking>()
                .HasIndex(b => b.TourId);
        }
    }
}