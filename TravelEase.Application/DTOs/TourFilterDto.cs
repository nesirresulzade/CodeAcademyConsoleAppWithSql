using TravelEase.Application.Enums;

namespace TravelEase.Application.DTOs;

public class TourFilterDto
{
    public string? Destination { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public DateOnly? From { get; set; }
    public DateOnly? To { get; set; }
    public SortDirection Direction { get; set; } = SortDirection.Asc;
}
