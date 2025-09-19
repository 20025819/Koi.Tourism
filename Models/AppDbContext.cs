using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Koi.Tourism.Models
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Agency> Agencies => Set<Agency>();
        public DbSet<TourGuide> TourGuides => Set<TourGuide>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<TourPackage> TourPackages => Set<TourPackage>();
        public DbSet<PackageImage> PackageImages => Set<PackageImage>();
        public DbSet<TourPackageGuide> TourPackageGuides => Set<TourPackageGuide>();
        public DbSet<TourSlot> TourSlots => Set<TourSlot>();
        public DbSet<Booking> Bookings => Set<Booking>();
        public DbSet<Payment> Payments => Set<Payment>();
        public DbSet<Feedback> Feedback => Set<Feedback>();

        protected override void OnModelCreating(ModelBuilder b)
        {
            base.OnModelCreating(b);

            b.Entity<TourPackageGuide>().HasKey(x => new { x.TourPackageId, x.TourGuideId });

            b.Entity<Booking>()
                .HasOne(x => x.Payment)
                .WithOne(x => x.Booking!)
                .HasForeignKey<Payment>(x => x.BookingId)
                .OnDelete(DeleteBehavior.Cascade);

            b.Entity<Booking>()
                .HasOne(x => x.Feedback)
                .WithOne(x => x.Booking!)
                .HasForeignKey<Feedback>(x => x.BookingId)
                .OnDelete(DeleteBehavior.Cascade);

            // Optional: index for faster admin filters
            b.Entity<Booking>().HasIndex(x => x.Status);
            b.Entity<Payment>().HasIndex(x => x.Status);
        }
    }
}
