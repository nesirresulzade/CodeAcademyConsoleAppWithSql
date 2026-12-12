using TravelEase.Domain.Enums;

namespace TravelEase.Application.DTOs;

public enum SortDirection { Asc = 1, Desc = 2 }

public record TourFilter(string? Destination = null, decimal? MinPrice = null,
    decimal? MaxPrice = null, DateOnly? From = null, DateOnly? To = null,
    SortDirection Direction = SortDirection.Asc);

public record BookingFilter(BookingStatus? Status = null, DateOnly? From = null,
    DateOnly? To = null, SortDirection Direction = SortDirection.Asc);

public record TourStatistics(string Name, int BookedSeats);
