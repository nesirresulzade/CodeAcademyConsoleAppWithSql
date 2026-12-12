using Spectre.Console;
using TravelEase.Application.DTOs;
using TravelEase.Application.Interfaces.Services;
using TravelEase.Domain.Entities;
using static TravelEase.Presentation.Screen;

namespace TravelEase.Presentation;

public class TourMenu
{
    private readonly ITourService tours;

    public TourMenu(ITourService tours)
    {
        this.tours = tours;
    }

    public void Show()
    {
        string[] options =
        {
            "Create tour", "All tours", "Tour by ID", "Update tour", "Delete tour",
            "Search tours", "Filter tours", "Available seats", "Most booked tours", "Back"
        };
        while (true)
        {
            Header("Tours · /back cancels input");
            string choice = Choose("Tours", options);
            if (choice == "Back") return;
            Run(() => Execute(choice));
        }
    }

    private void Execute(string choice)
    {
        switch (choice)
        {
            case "All tours": ListTours(tours.GetAll()); break;
            case "Tour by ID": Details(tours.GetById(Number("Tour ID"))); break;
            case "Available seats":
                int free = tours.GetAvailableSeats(Number("Tour ID"));
                Console.WriteLine($"Available seats: {free}");
                break;
            case "Search tours": ListTours(tours.SearchTours(Read("Name or destination"))); break;
            case "Filter tours": Filter(); break;
            case "Create tour": Create(); break;
            case "Update tour": Edit(tours.GetById(Number("Tour ID"))); break;
            case "Delete tour":
                Tour tour = tours.GetById(Number("Tour ID"));
                if (Confirm($"Delete {tour.Name}?"))
                {
                    tours.Delete(tour.Id);
                    Success("Tour deleted.");
                }
                break;
            case "Most booked tours":
                var results = tours.GetMostBookedTours(Number("Top count"));
                Forms.Pages(results, new[] { "Tour", "Booked seats" },
                    t => new[] { Markup.Escape(t.Name), t.BookedSeats.ToString() });
                break;
        }
    }

    private void ListTours(IReadOnlyList<Tour> items)
    {
        Forms.Pages(items, new[] { "ID", "Tour", "Destination", "Date", "AZN", "Free / Total" }, t =>
        {
            int free = tours.GetAvailableSeats(t.Id);
            string color = free == 0 ? "red" : free <= t.Capacity * 0.2 ? "yellow" : "green";
            if (t.StartDate < DateOnly.FromDateTime(DateTime.Today)) color = "grey";
            return new[] { t.Id.ToString(), Markup.Escape(t.Name), Markup.Escape(t.Destination),
                t.StartDate.ToString("dd.MM.yyyy"), t.Price.ToString("F2"), $"[{color}]{free} / {t.Capacity}[/]" };
        });
    }

    private void Details(Tour tour)
    {
        ListTours(new[] { tour });
        int booked = tour.Capacity - tours.GetAvailableSeats(tour.Id);
        double ratio = (double)booked / tour.Capacity;
        int blocks = (int)(ratio * 20);
        AnsiConsole.MarkupLine($"Occupancy  [aqua]{new string('█', blocks)}[/][grey]{new string('░', 20 - blocks)}[/] {ratio:P0}");
    }

    private void Filter()
    {
        Console.WriteLine("Press Enter to skip any filter.");
        TourFilterDto filter = new TourFilterDto
        {
            Destination = Read("Destination"),
            MinPrice = Forms.Price("Minimum", true),
            MaxPrice = Forms.Price("Maximum", true),
            From = Forms.Date("From", true),
            To = Forms.Date("To", true),
            Direction = Forms.Direction("price")
        };
        ListTours(tours.FilterTours(filter));
    }

    private void Create()
    {
        Tour tour = new Tour
        {
            Name = Read("Tour name"),
            Destination = Read("Destination"),
            StartDate = Forms.Date("Start date")!.Value,
            Price = Forms.Price("Price")!.Value,
            Capacity = Number("Capacity")
        };
        if (Confirm($"Create {tour.Name} · {tour.Price:F2} AZN?"))
            Success($"Tour #{tours.Create(tour)} created.");
    }

    private void Edit(Tour tour)
    {
        Details(tour);
        switch (Choose("Edit field", "Name", "Destination", "Date", "Price", "Capacity", "Back"))
        {
            case "Name": tour.Name = Read("New name"); break;
            case "Destination": tour.Destination = Read("Destination"); break;
            case "Date": tour.StartDate = Forms.Date("Start date")!.Value; break;
            case "Price": tour.Price = Forms.Price("Price")!.Value; break;
            case "Capacity": tour.Capacity = Number("Capacity"); break;
            default: return;
        }
        if (!Confirm("Save changes?")) return;
        tours.Update(tour);
        Success("Tour updated.");
    }
}
