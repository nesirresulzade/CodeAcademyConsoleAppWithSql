using Microsoft.EntityFrameworkCore;
using TravelEase.Domain.Entities;

namespace TravelEase.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext() { }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Tour> Tours { get; set; }
    public DbSet<Booking> Bookings { get; set; }
    public DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (optionsBuilder.IsConfigured)
            return;

        string connectionString = @"Server=localhost\SQLEXPRESS;Database=TravelEaseDb;Trusted_Connection=True;TrustServerCertificate=True;";
        optionsBuilder.UseSqlServer(connectionString);
    }

    // Konsolda növbəti əməliyyat məlumatları yenidən bazadan oxuyur.
    public override int SaveChanges()
    {
        try
        {
            return base.SaveChanges();
        }
        finally
        {
            ChangeTracker.Clear();
        }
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

        var booking = modelBuilder.Entity<Booking>();
        booking.Property(b => b.CustomerName).HasMaxLength(150);
        booking.Property(b => b.UnitPrice).HasPrecision(18, 2);
        booking.Property(b => b.TotalPrice).HasPrecision(28, 2);
        booking.Property(b => b.Status).HasConversion<string>().HasMaxLength(20);
        booking.Property(b => b.CreatedAt).HasColumnType("datetime");
        booking.Property(b => b.UpdatedAt).HasColumnType("datetime");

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
