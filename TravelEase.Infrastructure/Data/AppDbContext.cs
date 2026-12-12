using Microsoft.EntityFrameworkCore;
using TravelEase.Domain.Entities;

namespace TravelEase.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public DbSet<Tour> Tours { get; set; }
    public DbSet<Booking> Bookings { get; set; }
    public DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        string connectionString = @"Server=.\SQLEXPRESS;Database=TravelEaseDb;Trusted_Connection=True;TrustServerCertificate=True;";
        optionsBuilder.UseSqlServer(connectionString);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var tour = modelBuilder.Entity<Tour>();
        tour.Property(t => t.Name).HasMaxLength(150);
        tour.Property(t => t.Destination).HasMaxLength(100);
        tour.Property(t => t.Price).HasPrecision(18, 2);

        var user = modelBuilder.Entity<User>();
        user.Property(u => u.FullName).HasMaxLength(150);
        user.Property(u => u.Email).HasMaxLength(255).UseCollation("Latin1_General_100_CI_AS");
        user.HasIndex(u => u.Email).IsUnique();
        user.Property(u => u.Role).HasConversion<string>().HasMaxLength(20);

        var booking = modelBuilder.Entity<Booking>();
        booking.Property(b => b.CustomerName).HasMaxLength(150);
        booking.Property(b => b.Status).HasConversion<string>().HasMaxLength(20);

        booking.HasOne<Tour>()
            .WithMany()
            .HasForeignKey(b => b.TourId)
            .OnDelete(DeleteBehavior.Restrict);

        booking.HasOne<User>()
            .WithMany()
            .HasForeignKey(b => b.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
