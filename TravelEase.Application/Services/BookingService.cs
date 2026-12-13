using TravelEase.Domain.Entities;
using TravelEase.Domain.Enums;
using TravelEase.Application.DTOs;
using TravelEase.Application.Constans;
using TravelEase.Application.Interfaces;
using TravelEase.Application.Validators;
using TravelEase.Application.Interfaces.Services;

namespace TravelEase.Application.Services;

public class BookingService(IUnitOfWork work, User currentUser) : IBookingService
{
    private Booking Find(int id, bool forUpdate)
    {
        var booking = forUpdate ? work.Bookings.GetForUpdate(id) : work.Bookings.GetById(id);
        if (booking == null)
            throw new InvalidOperationException(Messages.BookingNotFound);
        return booking;
    }

    private void CheckCapacity(int tourId, int seats, int previousSeats)
    {
        var tour = work.Tours.GetForUpdate(tourId)
            ?? throw new InvalidOperationException(Messages.TourNotFound);
        if (tour.StartDate < DateOnly.FromDateTime(DateTime.Today))
            throw new InvalidOperationException(Messages.InvalidTourDate);

        int available = work.Tours.GetAvailableSeats(tourId);
        BookingValidator.CheckSeats(seats, available + previousSeats);
    }

    public int Create(int tourId, string customerName, int seats)
    {
        var booking = new Booking
        {
            UserId = currentUser.Id,
            TourId = tourId,
            CustomerName = UserValidator.FullName(customerName),
            SeatCount = seats
        };
        work.ExecuteInTransaction(() =>
        {
            CheckCapacity(tourId, seats, 0);
            booking.Id = work.Bookings.Create(booking);
        });
        return booking.Id;
    }

    public Booking GetById(int id) => Find(id, false);

    public IReadOnlyList<Booking> GetAll() => work.Bookings.GetAll();

    public void Update(int id, int tourId, string customerName, int seats)
    {
        customerName = UserValidator.FullName(customerName);
        work.ExecuteInTransaction(() =>
        {
            var booking = Find(id, true);
            if (booking.Status != BookingStatus.Active)
                throw new InvalidOperationException(Messages.CanceledBookingCannotBeUpdated);

            int previousSeats = booking.TourId == tourId ? booking.SeatCount : 0;
            CheckCapacity(tourId, seats, previousSeats);
            booking.CustomerName = customerName;
            booking.TourId = tourId;
            booking.SeatCount = seats;
            work.Bookings.Update(booking);
        });
    }

    public void CancelBooking(int id)
    {
        work.ExecuteInTransaction(() =>
        {
            var booking = Find(id, true);
            if (booking.Status == BookingStatus.Cancelled)
                return;
            booking.Status = BookingStatus.Cancelled;
            work.Bookings.Update(booking);
        });
    }

    public void Delete(int id)
    {
        work.ExecuteInTransaction(() => work.Bookings.Delete(Find(id, true).Id));
    }

    public IReadOnlyList<Booking> GetBookingsByTour(int tourId) => work.Bookings.GetBookingsByTour(tourId);

    public IReadOnlyList<Booking> SearchBookings(string name) => work.Bookings.SearchBookings(name.Trim());

    public IReadOnlyList<Booking> FilterBookings(BookingFilterDto filter)
    {
        FilterValidator.Validate(filter);
        return work.Bookings.FilterBookings(filter);
    }
}
