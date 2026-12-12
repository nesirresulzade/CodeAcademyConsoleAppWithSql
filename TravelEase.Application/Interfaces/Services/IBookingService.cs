using TravelEase.Domain.Entities;
using TravelEase.Domain.Enums;
using TravelEase.Application.DTOs;

namespace TravelEase.Application.Interfaces.Services;

public interface IBookingService
{
    int Create(int tourId, string customerName, int seats);
    Booking GetById(int id);
    IReadOnlyList<Booking> GetAll();
    void Update(int id, int tourId, string customerName, int seats);
    void CancelBooking(int id);
    void Delete(int id);
    IReadOnlyList<Booking> GetBookingsByTour(int tourId);
    IReadOnlyList<Booking> SearchBookings(string name);
    IReadOnlyList<Booking> FilterBookings(BookingFilterDto filter);
}
