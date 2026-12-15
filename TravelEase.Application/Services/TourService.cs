using TravelEase.Domain.Entities;
using TravelEase.Application.DTOs;

using TravelEase.Application.Interfaces;
using TravelEase.Application.Validators;
using TravelEase.Application.Interfaces.Services;
using TravelEase.Application.Constans;

namespace TravelEase.Application.Services;

public class TourService(IUnitOfWork work) : ITourService
{
    public int Create(Tour tour)
    {
        TourValidator.Validate(tour);
        work.ExecuteInTransaction(() =>
        {
            if (work.Tours.ExistsForCreate(tour))
                throw new InvalidOperationException(Messages.TourAlreadyExists);

            tour.Id = work.Tours.Create(tour);
        });
        return tour.Id;
    }

    public IReadOnlyList<Tour> GetAll() => work.Tours.GetAll();

    public Tour GetById(int id) => work.Tours.GetById(id)
        ?? throw new InvalidOperationException(Messages.TourNotFound);

    public void Update(Tour tour)
    {
        TourValidator.Validate(tour);
        work.ExecuteInTransaction(() =>
        {
            var previous = work.Tours.GetForUpdate(tour.Id)
                ?? throw new InvalidOperationException(Messages.TourNotFound);
            int reserved = previous.Capacity - work.Tours.GetAvailableSeats(tour.Id);
            if (tour.Capacity < reserved)
                throw new InvalidOperationException(Messages.TourCapacityBelowBookedSeats);
            work.Tours.Update(tour);
        });
    }

    public void Delete(int id)
    {
        work.ExecuteInTransaction(() =>
        {
            if (work.Tours.GetForUpdate(id) == null)
                throw new InvalidOperationException(Messages.TourNotFound);
            if (work.Bookings.GetBookingsByTour(id).Count > 0)
                throw new InvalidOperationException(Messages.TourWithBookingsCannotBeDeleted);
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
        if (topCount <= 0)
            throw new ArgumentException(Messages.InvalidTourCount);
        return work.Tours.GetMostBookedTours(topCount);
    }
}
