using Microsoft.EntityFrameworkCore;

namespace Cenima.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }

        public DbSet<Movie> Movies { get; set; }

        public DbSet<Hall> Halls { get; set; }

        public DbSet<ShowTime>Shows { get; set; }
        public DbSet<Booking> Bookings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .HasMany(a => a.Bookings)
                .WithOne(a => a.User)
                .HasForeignKey(a => a.UserId);

            modelBuilder.Entity<Movie>()
                .HasMany(a => a.ShowTimes)
                .WithOne(a => a.Movie)
                .HasForeignKey(a => a.MovieId);

            modelBuilder.Entity<Hall>()
                .HasMany(a=>a.ShowTimes)
                .WithOne(a=>a.Hall)
                .HasForeignKey(a=>a.HallId);

            modelBuilder.Entity<ShowTime>()
                .HasMany(a => a.Books)
                .WithOne(a => a.Showtime)
                .HasForeignKey(a => a.ShowTimeId);
        }

    }
}
