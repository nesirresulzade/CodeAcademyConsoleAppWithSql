using System.Globalization;
using TravelEase.Application.Constans;
using TravelEase.Domain.Entities;

namespace TravelEase.Application.Validators;

public static class TourValidator
{
    // SQL Server maps Tour.Price as decimal(18, 2).
    public const decimal MaxPrice = 9_999_999_999_999_999.99m;
    public static DateOnly EarliestStartDate => DateOnly.FromDateTime(DateTime.Today).AddDays(1);

    public static string? NormalizeName(string? name)
    {
        name = name?.Trim();
        if (name is null || name.Length is < 3 or > 150 || !name.All(char.IsLetter))
            return null;

        var culture = CultureInfo.GetCultureInfo("az-Latn-AZ");
        string lower = name.ToLower(culture);
        return char.ToUpper(lower[0], culture) + lower[1..];
    }

    public static void Validate(Tour tour)
    {
        tour.Name = NormalizeName(tour.Name) ?? throw new ArgumentException(Messages.InvalidTourName);
        tour.Destination = tour.Destination.Trim();
        if (tour.Destination.Length is < 2 or > 100)
            throw new ArgumentException(Messages.InvalidTourDestination);
        if (tour.StartDate < EarliestStartDate)
            throw new ArgumentException(Messages.TourStartDateMustBeFuture);
        if (tour.Price <= 0 || Math.Round(tour.Price, 2) != tour.Price)
            throw new ArgumentException(Messages.InvalidTourPrice);
        if (tour.Price > MaxPrice)
            throw new ArgumentException(Messages.TourPriceTooLarge);
        if (tour.Capacity <= 0)
            throw new ArgumentException(Messages.InvalidTourCapacity);
    }
}
