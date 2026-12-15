using Microsoft.EntityFrameworkCore;
using TravelEase.Application.Interfaces.Repositories;
using TravelEase.Domain.Entities;
using TravelEase.Infrastructure.Data;
using TravelEase.Application.DTOs;
using TravelEase.Application.Enums;
using TravelEase.Domain.Enums;

namespace TravelEase.Infrastructure.Repositories;

public class TourRepository : ITourRepository
{
    private readonly AppDbContext db;

    public TourRepository(AppDbContext db)
    {
        this.db = db;
    }

    public bool ExistsForCreate(Tour tour)
    {
        // Eyni tur paralel yaradılmasın deyə yoxlama və əlavə etmə bir tranzaksiyada aparılır.
        return db.Tours
            .FromSqlRaw("SELECT * FROM [Tours] WITH (UPDLOCK, HOLDLOCK)")
            .Any(t => t.Destination == tour.Destination
                   && t.StartDate == tour.StartDate
                   && t.Price == tour.Price
                   && t.Capacity == tour.Capacity);
    }

    public int Create(Tour item)
    {
        db.Tours.Add(item);
        db.SaveChanges();
        return item.Id;
    }

    public Tour? GetById(int id)
    {
        return db.Tours.AsNoTracking().FirstOrDefault(item => item.Id == id);
    }

    public Tour? GetForUpdate(int id)
    {
        // Kilid tranzaksiya bitənə qədər saxlanılır.
        return db.Tours
            .FromSql($"SELECT * FROM [Tours] WITH (UPDLOCK, HOLDLOCK) WHERE [Id] = {id}")
            .AsNoTracking()
            .SingleOrDefault();
    }

    public void Update(Tour item)
    {
        db.Tours.Update(item);
        db.SaveChanges();
    }

    public void Delete(int id)
    {
        db.Tours.Where(item => item.Id == id).ExecuteDelete();
    }

    public IReadOnlyList<Tour> GetAll()
    {
        return db.Tours.AsNoTracking().OrderBy(t => t.Id).ToList();
    }

    public IReadOnlyList<Tour> SearchTours(string keyword)
    {
        return db.Tours.AsNoTracking()
            .Where(t => t.Name.Contains(keyword) || t.Destination.Contains(keyword))
            .OrderBy(t => t.Id).ToList();
    }

    public IReadOnlyList<Tour> FilterTours(TourFilterDto filter)
    {
        var query = db.Tours.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(filter.Destination))
            query = query.Where(t => t.Destination == filter.Destination.Trim());
        if (filter.MinPrice.HasValue)
            query = query.Where(t => t.Price >= filter.MinPrice.Value);
        if (filter.MaxPrice.HasValue)
            query = query.Where(t => t.Price <= filter.MaxPrice.Value);
        if (filter.From.HasValue)
            query = query.Where(t => t.StartDate >= filter.From.Value);
        if (filter.To.HasValue)
            query = query.Where(t => t.StartDate <= filter.To.Value);

        if (filter.Direction == SortDirection.Desc)
            return query.OrderByDescending(t => t.Price).ThenBy(t => t.Id).ToList();

        return query.OrderBy(t => t.Price).ThenBy(t => t.Id).ToList();
    }

    public int GetAvailableSeats(int tourId)
    {
        return db.Tours.Where(t => t.Id == tourId)
            .Select(t => t.Capacity - db.Bookings
                .Where(b => b.TourId == t.Id && b.Status == BookingStatus.Active)
                .Sum(b => b.SeatCount))
            .Single();
    }

    public IReadOnlyList<TourStatisticsDto> GetMostBookedTours(int topCount)
    {
        return db.Tours.Select(t => new TourStatisticsDto
            {
                Name = t.Name,
                BookedSeats = db.Bookings
                    .Where(b => b.TourId == t.Id && b.Status == BookingStatus.Active)
                    .Sum(b => b.SeatCount)
            })
            .OrderByDescending(t => t.BookedSeats)
            .ThenBy(t => t.Name)
            .Take(topCount)
            .ToList();
    }
}
