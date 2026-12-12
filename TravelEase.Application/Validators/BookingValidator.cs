using TravelEase.Domain.Entities;
using TravelEase.Domain.Enums;
using TravelEase.Application.DTOs;

namespace TravelEase.Application.Validators;

public static class BookingValidator
{
    public static void CheckSeats(int requested, int available)
    {
        if (requested <= 0)
            throw new ArgumentException("Yer sayı müsbət olmalıdır.");
        if (requested > available)
            throw new InvalidOperationException("Kifayət qədər boş yer yoxdur.");
    }
}
