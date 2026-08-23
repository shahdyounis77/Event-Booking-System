using Microsoft.EntityFrameworkCore;
using ProjectEventBooking.Models;

namespace ProjectEventBooking.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<Event> Events => Set<Event>();
        public DbSet<Booking> Bookings => Set<Booking>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>().HasIndex(u => u.UserName).IsUnique();

            modelBuilder.Entity<Booking>()
                .HasIndex(b => new { b.UserId, b.EventId })
                .IsUnique();
        }
    }

    public static class DbSeeder
    {
        public static void Seed(AppDbContext db)
        {
            if (!db.Users.Any())
            {
                db.Users.Add(new User { UserName = "admin", Password = "admin" });
                db.Users.Add(new User { UserName = "shahd", Password = "1234" });
            }

          

            db.SaveChanges();
        }
    }
}