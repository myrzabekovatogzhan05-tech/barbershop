using BarberShop.API.Models;
using Microsoft.EntityFrameworkCore;

namespace BarberShop.API.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Master> Masters { get; set; }
    public DbSet<Service> Services { get; set; }
    public DbSet<MasterService> MasterServices { get; set; }
    public DbSet<Booking> Bookings { get; set; }
    public DbSet<WorkHours> WorkHours { get; set; }
    public DbSet<WorkException> WorkExceptions { get; set; }
    public DbSet<Review> Reviews { get; set; }
    public DbSet<Payment> Payments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User configuration
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
            entity.Property(e => e.PasswordHash).IsRequired();
            entity.Property(e => e.Role).IsRequired().HasMaxLength(20);
        });

        // Master configuration
        modelBuilder.Entity<Master>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.User)
                  .WithOne()
                  .HasForeignKey<Master>(e => e.UserId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // MasterService configuration (many-to-many)
        modelBuilder.Entity<MasterService>(entity =>
        {
            entity.HasKey(e => new { e.MasterId, e.ServiceId });
            entity.HasOne(e => e.Master)
                  .WithMany(m => m.MasterServices)
                  .HasForeignKey(e => e.MasterId)
                  .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Service)
                  .WithMany(s => s.MasterServices)
                  .HasForeignKey(e => e.ServiceId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Service configuration
        modelBuilder.Entity<Service>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.Price).HasColumnType("decimal(10,2)");
        });

        // Booking configuration
        modelBuilder.Entity<Booking>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.Client)
                  .WithMany()
                  .HasForeignKey(e => e.ClientId)
                  .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.Master)
                  .WithMany()
                  .HasForeignKey(e => e.MasterId)
                  .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Service)
                  .WithMany()
                  .HasForeignKey(e => e.ServiceId)
                  .OnDelete(DeleteBehavior.Restrict);
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.ClientName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.ClientPhone).IsRequired().HasMaxLength(20);
        });

        // WorkHours configuration
        modelBuilder.Entity<WorkHours>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.Master)
                  .WithMany()
                  .HasForeignKey(e => e.MasterId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // WorkException configuration
        modelBuilder.Entity<WorkException>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.Master)
                  .WithMany()
                  .HasForeignKey(e => e.MasterId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Review configuration
        modelBuilder.Entity<Review>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.Booking)
                  .WithOne()
                  .HasForeignKey<Review>(e => e.BookingId)
                  .OnDelete(DeleteBehavior.Cascade);
            entity.Property(e => e.Rating).HasPrecision(2, 1);
        });

        // Payment configuration
        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.Booking)
                  .WithOne()
                  .HasForeignKey<Payment>(e => e.BookingId)
                  .OnDelete(DeleteBehavior.Cascade);
            entity.Property(e => e.Amount).HasColumnType("decimal(10,2)");
        });
    }
}



