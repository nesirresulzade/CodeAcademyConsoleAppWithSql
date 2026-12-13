using TravelEase.Domain.Entities;
using TravelEase.Domain.Enums;
using TravelEase.Application.DTOs;
using TravelEase.Application.Constans;

namespace TravelEase.Application.Validators;

public static class TourValidator
{
    // SQL Server maps Tour.Price as decimal(18, 2).
    public const decimal MaxPrice = 9_999_999_999_999_999.99m;

    public static void Validate(Tour tour)
    {
        tour.Name = tour.Name.Trim();
        tour.Destination = tour.Destination.Trim();
        if (tour.Name.Length is < 3 or > 150)
            throw new ArgumentException(Messages.InvalidTourName);
        if (tour.Destination.Length is < 2 or > 100)
            throw new ArgumentException(Messages.InvalidTourDestination);
        if (tour.StartDate < DateOnly.FromDateTime(DateTime.Today))
            throw new ArgumentException(Messages.InvalidTourDate);
        if (tour.Price <= 0 || Math.Round(tour.Price, 2) != tour.Price)
            throw new ArgumentException(Messages.InvalidTourPrice);
        if (tour.Price > MaxPrice)
            throw new ArgumentException(Messages.TourPriceTooLarge);
        if (tour.Capacity <= 0)
            throw new ArgumentException(Messages.InvalidTourCapacity);
    }
}
