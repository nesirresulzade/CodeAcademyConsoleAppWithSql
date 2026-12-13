using TravelEase.Application.Enums;
using TravelEase.Application.DTOs;
using TravelEase.Application.Constans;

namespace TravelEase.Application.Validators;

public static class FilterValidator
{
    public static void Validate(TourFilterDto filter)
    {
        CheckRange(filter.From, filter.To, filter.Direction);
        if (filter.MinPrice < 0 || filter.MaxPrice < 0 || filter.MinPrice > filter.MaxPrice)
            throw new ArgumentException(Messages.InvalidPriceRange);
    }

    public static void Validate(BookingFilterDto filter)
    {
        CheckRange(filter.From, filter.To, filter.Direction);
        if (filter.Status.HasValue && !Enum.IsDefined(filter.Status.Value))
            throw new ArgumentException(Messages.InvalidBookingStatus);
    }

    private static void CheckRange(DateOnly? from, DateOnly? to, SortDirection direction)
    {
        if (from > to || !Enum.IsDefined(direction))
            throw new ArgumentException(Messages.InvalidDateRangeOrSort);
    }
}
