using TravelEase.Application.Enums;
using TravelEase.Domain.Enums;

namespace TravelEase.Application.DTOs;

public class BookingFilterDto
{
    public BookingStatus? Status { get; set; }
    public DateOnly? From { get; set; }
    public DateOnly? To { get; set; }
    public SortDirection Direction { get; set; } = SortDirection.Asc;
}
