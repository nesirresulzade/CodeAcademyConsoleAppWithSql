using Microsoft.EntityFrameworkCore;
using TravelEase.Application.Interfaces.Repositories;
using TravelEase.Domain.Entities;
using TravelEase.Infrastructure.Data;
using TravelEase.Application.DTOs;
using TravelEase.Application.Enums;
using TravelEase.Domain.Enums;

namespace TravelEase.Infrastructure.Repositories;

public class BookingRepository : IBookingRepository
{
    private readonly AppDbContext db;

    public BookingRepository(AppDbContext db)
    {
        this.db = db;
    }

    public int Create(Booking item)
    {
        db.Bookings.Add(item);
        db.SaveChanges();
        return item.Id;
    }

    public Booking? GetById(int id)
    {
        return db.Bookings.AsNoTracking().FirstOrDefault(item => item.Id == id);
    }

    public Booking? GetForUpdate(int id)
    {
        // Kilid tranzaksiya bitənə qədər saxlanılır.
        return db.Bookings
            .FromSql($"SELECT * FROM [Bookings] WITH (UPDLOCK, HOLDLOCK) WHERE [Id] = {id}")
            .AsNoTracking()
            .SingleOrDefault();
    }

    public Booking? FindCancelled(int tourId, int userId, string customerName, int seats)
    {
        return db.Bookings.AsNoTracking()
            .Where(b => b.TourId == tourId && b.UserId == userId && b.Status == BookingStatus.Cancelled
                && b.CustomerName == customerName && b.SeatCount == seats)
            .OrderByDescending(b => b.UpdatedAt).ThenByDescending(b => b.Id)
            .FirstOrDefault();
    }

    public bool HasActiveBookingAtDifferentPrice(int tourId, int userId, decimal price)
    {
        return db.Bookings.Any(b => b.TourId == tourId && b.UserId == userId
            && b.Status == BookingStatus.Active && b.UnitPrice != price);
    }

    public void Update(Booking item)
    {
        db.Bookings.Update(item);
        db.SaveChanges();
    }

    public void Delete(int id)
    {
        db.Bookings.Where(item => item.Id == id).ExecuteDelete();
    }

    public IReadOnlyList<Booking> GetAll()
    {
        return db.Bookings.AsNoTracking().OrderBy(b => b.Id).ToList();
    }

    public IReadOnlyList<Booking> GetBookingsByTour(int tourId)
    {
        return db.Bookings.AsNoTracking().Where(b => b.TourId == tourId).OrderBy(b => b.Id).ToList();
    }

    public IReadOnlyList<Booking> SearchBookings(string customerName)
    {
        return db.Bookings.AsNoTracking().Where(b => b.CustomerName.Contains(customerName))
            .OrderBy(b => b.Id).ToList();
    }

    public IReadOnlyList<Booking> FilterBookings(BookingFilterDto filter)
    {
        var query = db.Bookings.AsNoTracking();
        if (filter.Status.HasValue)
            query = query.Where(b => b.Status == filter.Status.Value);
        if (filter.From.HasValue)
            query = query.Where(b => DateOnly.FromDateTime(b.CreatedAt) >= filter.From.Value);
        if (filter.To.HasValue)
            query = query.Where(b => DateOnly.FromDateTime(b.CreatedAt) <= filter.To.Value);

        if (filter.Direction == SortDirection.Desc)
            return query.OrderByDescending(b => b.SeatCount).ThenBy(b => b.Id).ToList();

        return query.OrderBy(b => b.SeatCount).ThenBy(b => b.Id).ToList();
    }
}
