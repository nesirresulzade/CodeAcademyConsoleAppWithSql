using TravelEase.Domain.Entities;
using TravelEase.Domain.Enums;
using TravelEase.Application.DTOs;

namespace TravelEase.Application.Interfaces.Repositories;

public interface IBookingRepository
{
    int Create(Booking booking);
    Booking? GetById(int id);
    Booking? GetForUpdate(int id);
    void Update(Booking booking);
    void Delete(int id);

    // A null userId allows administrators to query all customers.
    IReadOnlyList<Booking> GetAll(int? userId);
    IReadOnlyList<Booking> GetBookingsByTour(int tourId, int? userId);
    IReadOnlyList<Booking> SearchBookings(string customerName, int? userId);
    IReadOnlyList<Booking> FilterBookings(BookingFilterDto filter, int? userId);
}
