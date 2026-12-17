using TravelEase.Domain.Entities;
using TravelEase.Domain.Enums;
using TravelEase.Application.DTOs;

namespace TravelEase.Application.Interfaces.Repositories;

public interface IBookingRepository
{
    int Create(Booking booking);
    Booking? GetById(int id);
    Booking? GetForUpdate(int id);
    Booking? FindCancelled(int tourId, int userId, string customerName, int seats);
    bool HasActiveBookingAtDifferentPrice(int tourId, int userId, decimal price);
    void Update(Booking booking);
    void Delete(int id);

    IReadOnlyList<Booking> GetAll();
    IReadOnlyList<Booking> GetBookingsByTour(int tourId);
    IReadOnlyList<Booking> SearchBookings(string customerName);
    IReadOnlyList<Booking> FilterBookings(BookingFilterDto filter);
}
