using TravelEase.Domain.Entities;
using TravelEase.Domain.Enums;
using TravelEase.Application.DTOs;

using TravelEase.Application.Interfaces;
using TravelEase.Application.Validators;
using TravelEase.Application.Interfaces.Services;

namespace TravelEase.Application.Services;

public class TourService(IUnitOfWork work, User currentUser) : ITourService
{
    private void RequireAdmin()
    {
        if (currentUser.Role != UserRole.Admin)
            throw new UnauthorizedAccessException("Bu əməliyyat yalnız admin üçündür.");
    }

    public int Create(Tour tour)
    {
        RequireAdmin();
        TourValidator.Validate(tour);
        return work.Tours.Create(tour);
    }

    public IReadOnlyList<Tour> GetAll() => work.Tours.GetAll();

    public Tour GetById(int id) => work.Tours.GetById(id)
        ?? throw new InvalidOperationException("Tur tapılmadı.");

    public void Update(Tour tour)
    {
        RequireAdmin();
        TourValidator.Validate(tour);
        work.ExecuteInTransaction(() =>
        {
            var previous = work.Tours.GetForUpdate(tour.Id)
                ?? throw new InvalidOperationException("Tur tapılmadı.");
            int reserved = previous.Capacity - work.Tours.GetAvailableSeats(tour.Id);
            if (tour.Capacity < reserved)
                throw new InvalidOperationException("Tutum tutulmuş yerlərdən az ola bilməz.");
            work.Tours.Update(tour);
        });
    }

    public void Delete(int id)
    {
        RequireAdmin();
        work.ExecuteInTransaction(() =>
        {
            if (work.Tours.GetForUpdate(id) == null)
                throw new InvalidOperationException("Tur tapılmadı.");
            if (work.Bookings.GetBookingsByTour(id, null).Count > 0)
                throw new InvalidOperationException("Rezervasiyası olan tur silinə bilməz.");
            work.Tours.Delete(id);
        });
    }

    public IReadOnlyList<Tour> SearchTours(string keyword) => work.Tours.SearchTours(keyword.Trim());

    public IReadOnlyList<Tour> FilterTours(TourFilterDto filter)
    {
        FilterValidator.Validate(filter);
        return work.Tours.FilterTours(filter);
    }

    public int GetAvailableSeats(int tourId) => work.Tours.GetAvailableSeats(GetById(tourId).Id);

    public IReadOnlyList<TourStatisticsDto> GetMostBookedTours(int topCount)
    {
        RequireAdmin();
        if (topCount <= 0)
            throw new ArgumentException("Tur sayı müsbət olmalıdır.");
        return work.Tours.GetMostBookedTours(topCount);
    }
}
