using TravelEase.Domain.Entities;
using TravelEase.Domain.Enums;
using TravelEase.Application.DTOs;

namespace TravelEase.Application.Validators;

public static class TourValidator
{
    public static void Validate(Tour tour)
    {
        tour.Name = tour.Name.Trim();
        tour.Destination = tour.Destination.Trim();
        if (tour.Name.Length is < 3 or > 150)
            throw new ArgumentException("Tur adı 3–150 simvol olmalıdır.");
        if (tour.Destination.Length is < 2 or > 100)
            throw new ArgumentException("İstiqamət 2–100 simvol olmalıdır.");
        if (tour.StartDate < DateOnly.FromDateTime(DateTime.Today))
            throw new ArgumentException("Turun tarixi keçib.");
        if (tour.Price <= 0 || Math.Round(tour.Price, 2) != tour.Price)
            throw new ArgumentException("Qiymət müsbət olmalı və qəpik dəqiqliyi ilə yazılmalıdır.");
        if (tour.Capacity <= 0)
            throw new ArgumentException("Tutum müsbət olmalıdır.");
    }
}
