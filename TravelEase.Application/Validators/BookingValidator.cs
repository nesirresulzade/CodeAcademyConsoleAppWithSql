using TravelEase.Domain.Entities;
using TravelEase.Domain.Enums;
using TravelEase.Application.DTOs;
using TravelEase.Application.Constans;

namespace TravelEase.Application.Validators;

public static class BookingValidator
{
    public static void CheckSeats(int requested, int available)
    {
        if (requested <= 0)
            throw new ArgumentException(Messages.InvalidSeatCount);
        if (requested > available)
            throw new InvalidOperationException(Messages.NotEnoughAvailableSeats);
    }
}
