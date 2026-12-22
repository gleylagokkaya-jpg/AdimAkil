using AdimAkil.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AdimAkil.Data
{
    public class AppDbContext : IdentityDbContext<AppUser, AppRole, int>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Brand> Brands { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Car> Cars { get; set; }
        public DbSet<Location> Locations { get; set; }
        public DbSet<Reservation> Reservations { get; set; }
        public DbSet<ContactMessage> ContactMessages { get; set; }
        public DbSet<BlogPost> BlogPosts { get; set; }
        public DbSet<BlogComment> BlogComments { get; set; }
        public DbSet<BlogLike> BlogLikes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Car>(e =>
            {
                e.Property(x => x.DailyPrice).HasPrecision(18, 2);
                e.Property(x => x.Deposit).HasPrecision(18, 2);

                e.HasIndex(x => x.Plate).IsUnique();

                e.HasOne(x => x.Brand)
                 .WithMany(b => b.Cars)
                 .HasForeignKey(x => x.BrandId)
                 .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(x => x.Category)
                 .WithMany(c => c.Cars)
                 .HasForeignKey(x => x.CategoryId)
                 .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(x => x.CurrentLocation)
                 .WithMany(l => l.Cars)
                 .HasForeignKey(x => x.CurrentLocationId)
                 .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Location>(e =>
            {
                e.Property(x => x.ServiceFee).HasPrecision(18, 2);
            });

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

            modelBuilder.Entity<BlogPost>(e =>
            {
                e.HasIndex(x => x.Slug);
            });

            modelBuilder.Entity<BlogComment>(e =>
            {
                e.HasOne(x => x.BlogPost)
                 .WithMany(p => p.Comments)
                 .HasForeignKey(x => x.BlogPostId)
                 .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(x => x.User)
                 .WithMany(u => u.BlogComments)
                 .HasForeignKey(x => x.UserId)
                 .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(x => x.Parent)
                 .WithMany(p => p.Replies)
                 .HasForeignKey(x => x.ParentId)
                 .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<BlogLike>(e =>
            {
                e.HasIndex(x => new { x.BlogPostId, x.UserId }).IsUnique();

                e.HasOne(x => x.BlogPost)
                 .WithMany(p => p.Likes)
                 .HasForeignKey(x => x.BlogPostId)
                 .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(x => x.User)
                 .WithMany(u => u.BlogLikes)
                 .HasForeignKey(x => x.UserId)
                 .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
