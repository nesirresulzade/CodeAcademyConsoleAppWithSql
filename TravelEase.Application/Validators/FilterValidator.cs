using TravelEase.Application.Enums;
using TravelEase.Application.DTOs;

namespace TravelEase.Application.Validators;

public static class FilterValidator
{
    public static void Validate(TourFilterDto filter)
    {
        CheckRange(filter.From, filter.To, filter.Direction);
        if (filter.MinPrice < 0 || filter.MaxPrice < 0 || filter.MinPrice > filter.MaxPrice)
            throw new ArgumentException("Qiymət aralığı yanlışdır.");
    }

    public static void Validate(BookingFilterDto filter)
    {
        CheckRange(filter.From, filter.To, filter.Direction);
        if (filter.Status.HasValue && !Enum.IsDefined(filter.Status.Value))
            throw new ArgumentException("Status yanlışdır.");
    }

    private static void CheckRange(DateOnly? from, DateOnly? to, SortDirection direction)
    {
        if (from > to || !Enum.IsDefined(direction))
            throw new ArgumentException("Tarix aralığı və ya sıralama yanlışdır.");
    }
}
