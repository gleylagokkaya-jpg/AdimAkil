using AdimAkil.Models;
using Microsoft.EntityFrameworkCore;

namespace AdimAkil.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Brand> Brands { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Car> Cars { get; set; }
        public DbSet<Location> Locations { get; set; }
        public DbSet<Reservation> Reservations { get; set; }
        public DbSet<AppUser> Users { get; set; }
        public DbSet<ContactMessage> ContactMessages { get; set; }
        public DbSet<BlogPost> BlogPosts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ---- Car ----
            modelBuilder.Entity<Car>(e =>
            {
                e.Property(x => x.DailyPrice).HasPrecision(18, 2);
                e.Property(x => x.Deposit).HasPrecision(18, 2);

                e.HasOne(x => x.Brand)
                 .WithMany(b => b.Cars)
                 .HasForeignKey(x => x.BrandId)
                 .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(x => x.Category)
                 .WithMany(c => c.Cars)
                 .HasForeignKey(x => x.CategoryId)
                 .OnDelete(DeleteBehavior.Restrict);
            });

            // ---- Location ----
            modelBuilder.Entity<Location>(e =>
            {
                e.Property(x => x.ServiceFee).HasPrecision(18, 2);
            });

            // ---- Reservation ----
            modelBuilder.Entity<Reservation>(e =>
            {
                e.HasIndex(x => x.Code).IsUnique();
                e.Property(x => x.DailyPrice).HasPrecision(18, 2);
                e.Property(x => x.ExtrasTotal).HasPrecision(18, 2);
                e.Property(x => x.TotalPrice).HasPrecision(18, 2);

                e.HasOne(x => x.Car)
                 .WithMany(c => c.Reservations)
                 .HasForeignKey(x => x.CarId)
                 .OnDelete(DeleteBehavior.Restrict);

                // Aynı tabloya iki ilişki olduğu için Cascade kapatıldı (SQL Server multiple cascade paths hatası)
                e.HasOne(x => x.PickupLocation)
                 .WithMany()
                 .HasForeignKey(x => x.PickupLocationId)
                 .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(x => x.ReturnLocation)
                 .WithMany()
                 .HasForeignKey(x => x.ReturnLocationId)
                 .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(x => x.User)
                 .WithMany(u => u.Reservations)
                 .HasForeignKey(x => x.UserId)
                 .OnDelete(DeleteBehavior.SetNull);
            });

            // ---- AppUser ----
            modelBuilder.Entity<AppUser>(e =>
            {
                e.HasIndex(x => x.Email).IsUnique();
            });
        }
    }
}
