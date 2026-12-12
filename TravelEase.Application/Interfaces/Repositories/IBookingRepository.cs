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

    IReadOnlyList<Booking> GetAll();
    IReadOnlyList<Booking> GetBookingsByTour(int tourId);
    IReadOnlyList<Booking> SearchBookings(string customerName);
    IReadOnlyList<Booking> FilterBookings(BookingFilterDto filter);
}
