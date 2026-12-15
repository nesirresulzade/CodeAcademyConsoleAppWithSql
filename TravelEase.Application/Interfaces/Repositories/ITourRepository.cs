using TravelEase.Domain.Entities;
using TravelEase.Domain.Enums;
using TravelEase.Application.DTOs;

namespace TravelEase.Application.Interfaces.Repositories;

public interface ITourRepository
{
    bool ExistsForCreate(Tour tour);
    int Create(Tour tour);
    Tour? GetById(int id);
    IReadOnlyList<Tour> GetAll();
    void Update(Tour tour);
    void Delete(int id);
    IReadOnlyList<Tour> SearchTours(string keyword);
    IReadOnlyList<Tour> FilterTours(TourFilterDto filter);
    int GetAvailableSeats(int tourId);
    IReadOnlyList<TourStatisticsDto> GetMostBookedTours(int topCount);

    // Hold an update lock until the transaction ends.
    Tour? GetForUpdate(int id);
}
