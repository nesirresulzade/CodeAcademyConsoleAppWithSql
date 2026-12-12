using TravelEase.Domain.Entities;
using TravelEase.Domain.Enums;
using TravelEase.Application.DTOs;

namespace TravelEase.Application.Interfaces.Services;

public interface ITourService
{
    int Create(Tour tour);
    IReadOnlyList<Tour> GetAll();
    Tour GetById(int id);
    void Update(Tour tour);
    void Delete(int id);
    IReadOnlyList<Tour> SearchTours(string keyword);
    IReadOnlyList<Tour> FilterTours(TourFilterDto filter);
    int GetAvailableSeats(int tourId);
    IReadOnlyList<TourStatisticsDto> GetMostBookedTours(int topCount);
}
