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

    private Tour CheckCapacity(int tourId, int seats, int previousSeats, bool forUpdate = true)
    {
        var tour = (forUpdate ? work.Tours.GetForUpdate(tourId) : work.Tours.GetById(tourId))
            ?? throw new InvalidOperationException(Messages.TourNotFound);
        if (tour.StartDate < DateOnly.FromDateTime(DateTime.Today))
            throw new InvalidOperationException(Messages.InvalidTourDate);

        int available = work.Tours.GetAvailableSeats(tourId);
        BookingValidator.CheckSeats(seats, available + previousSeats);
        return tour;
    }

    public Booking? FindCancelled(int tourId, string customerName, int seats)
        => work.Bookings.FindCancelled(tourId, currentUser.Id, UserValidator.FullName(customerName), seats);

    public int Create(int tourId, string customerName, int seats, decimal? confirmedPrice = null, int? reactivateId = null)
    {
        int id = 0;
        work.ExecuteInTransaction(() =>
        {
            var tour = CheckCapacity(tourId, seats, 0);
            if ((confirmedPrice.HasValue || reactivateId.HasValue) && confirmedPrice != tour.Price)
                throw new InvalidOperationException(Messages.BookingQuoteChanged);
            id = CreateOrReactivate(tourId, tour.Price, customerName, seats, reactivateId);
        });
        return id;
    }

    private int CreateOrReactivate(int tourId, decimal price, string customerName, int seats, int? reactivateId)
    {
        customerName = UserValidator.FullName(customerName);
        var cancelled = work.Bookings.FindCancelled(tourId, currentUser.Id, customerName, seats);
        if (cancelled != null && !reactivateId.HasValue)
            throw new InvalidOperationException(Messages.CancelledBookingExists);
        if (cancelled?.Id != reactivateId)
            throw new InvalidOperationException(Messages.BookingQuoteChanged);
        if (work.Bookings.HasActiveBookingAtDifferentPrice(tourId, currentUser.Id, price))
            throw new InvalidOperationException(Messages.AnotherAccountRequired);

        if (cancelled != null)
        {
            var booking = Find(cancelled.Id, true);
            if (booking.Status != BookingStatus.Cancelled || booking.UpdatedAt != cancelled.UpdatedAt)
                throw new InvalidOperationException(Messages.BookingQuoteChanged);

            booking.Status = BookingStatus.Active;
            booking.UnitPrice = price;
            booking.TotalPrice = seats * price;
            booking.UpdatedAt = DateTime.Now;
            work.Bookings.Update(booking);
            return booking.Id;
        }

        return work.Bookings.Create(new Booking
        {
            UserId = currentUser.Id,
            TourId = tourId,
            CustomerName = customerName,
            SeatCount = seats,
            UnitPrice = price,
            TotalPrice = seats * price
        });
    }

    public Booking GetById(int id) => Find(id, false);

    public IReadOnlyList<Booking> GetAll() => work.Bookings.GetAll();

    public BookingUpdateQuote PreviewUpdate(Booking booking, int tourId, int seats)
        => GetQuote(booking, tourId, seats, false);

    private BookingUpdateQuote GetQuote(Booking booking, int tourId, int seats, bool forUpdate)
    {
        if (booking.Status != BookingStatus.Active)
            throw new InvalidOperationException(Messages.CanceledBookingCannotBeUpdated);

        int previousSeats = booking.TourId == tourId ? booking.SeatCount : 0;
        var tour = CheckCapacity(tourId, seats, previousSeats, forUpdate);
        return new BookingUpdateQuote(booking.Id, booking.TourId, tourId, booking.UpdatedAt,
            booking.SeatCount, seats, booking.TotalPrice, booking.UnitPrice, tour.Price);
    }

    public void Update(int id, int tourId, string customerName, int seats, BookingUpdateQuote? confirmed = null)
    {
        customerName = UserValidator.FullName(customerName);
        work.ExecuteInTransaction(() =>
        {
            var booking = Find(id, true);
            var quote = GetQuote(booking, tourId, seats, true);
            if (confirmed != null && quote != confirmed)
                throw new InvalidOperationException(Messages.BookingQuoteChanged);
            if (booking.CustomerName == customerName && booking.TourId == tourId && booking.SeatCount == seats)
                return;
            if (quote.RequiresPriceChoice && confirmed == null)
                throw new InvalidOperationException(Messages.BookingPriceChoiceRequired);
            if (booking.TourId != tourId && work.Bookings.HasActiveBookingAtDifferentPrice(tourId, booking.UserId, quote.TourPrice))
                throw new InvalidOperationException(Messages.AnotherAccountRequired);

            booking.TotalPrice = quote.NewTotal;
            if (quote.RequiresPriceChoice)
                booking.UnitPrice = quote.TourPrice;
            booking.CustomerName = customerName;
            booking.TourId = tourId;
            booking.SeatCount = seats;
            booking.UpdatedAt = DateTime.Now;
            work.Bookings.Update(booking);
        });
    }

    public int CreateAdditional(BookingUpdateQuote quote, string customerName, int? reactivateId = null)
    {
        int id = 0;
        work.ExecuteInTransaction(() =>
        {
            var booking = Find(quote.BookingId, true);
            if (booking.UserId == currentUser.Id)
                throw new InvalidOperationException(Messages.AnotherAccountRequired);
            if (!quote.RequiresPriceChoice || quote.TourId != booking.TourId ||
                GetQuote(booking, booking.TourId, quote.NewSeats, true) != quote)
                throw new InvalidOperationException(Messages.BookingQuoteChanged);

            id = CreateOrReactivate(quote.TourId, quote.TourPrice, customerName, quote.Difference, reactivateId);
        });
        return id;
    }

    public void CancelBooking(int id)
    {
        work.ExecuteInTransaction(() =>
        {
            var booking = Find(id, true);
            if (booking.Status == BookingStatus.Cancelled)
                return;
            booking.Status = BookingStatus.Cancelled;
            booking.UpdatedAt = DateTime.Now;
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
