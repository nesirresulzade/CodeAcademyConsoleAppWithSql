using TravelEase.Domain.Entities;
using TravelEase.Domain.Enums;
using TravelEase.Application.DTOs;

namespace TravelEase.Application.Interfaces.Services;

public interface IBookingService
{
    Booking? FindCancelled(int tourId, string customerName, int seats);
    int Create(int tourId, string customerName, int seats, decimal? confirmedPrice = null, int? reactivateId = null);
    Booking GetById(int id);
    IReadOnlyList<Booking> GetAll();
    BookingUpdateQuote PreviewUpdate(Booking booking, int tourId, int seats);
    void Update(int id, int tourId, string customerName, int seats, BookingUpdateQuote? confirmed = null);
    int CreateAdditional(BookingUpdateQuote quote, string customerName, int? reactivateId = null);
    void CancelBooking(int id);
    void Delete(int id);
    IReadOnlyList<Booking> GetBookingsByTour(int tourId);
    IReadOnlyList<Booking> SearchBookings(string name);
    IReadOnlyList<Booking> FilterBookings(BookingFilterDto filter);
}
