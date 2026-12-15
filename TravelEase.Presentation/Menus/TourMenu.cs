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
            "Tur yarat", "Butun turlar", "ID ile tur tap", "Turu yenile", "Turu sil",
            "Tur axtar", "Turlari filtrele", "Bos yerler", "En cox rezervasiya olunan turlar", "Geri"
        };
        while (true)
        {
            Header("Turlar · Legv etmek ucun /back yazin");
            string choice = Choose("Turlar", options);
            if (choice == "Geri") return;
            Run(() => Execute(choice));
        }
    }

    private void Execute(string choice)
    {
        switch (choice)
        {
            case "Butun turlar": ListTours(tours.GetAll()); break;
            case "ID ile tur tap": Details(tours.GetById(Number("Turun ID-si"))); break;
            case "Bos yerler":
                int free = tours.GetAvailableSeats(Number("Turun ID-si"));
                Console.WriteLine($"Bos yerler: {free}");
                break;
            case "Tur axtar": ListTours(tours.SearchTours(Read("Turun adi ve ya istiqameti"))); break;
            case "Turlari filtrele": Filter(); break;
            case "Tur yarat": Create(); break;
            case "Turu yenile": Edit(tours.GetById(Number("Turun ID-si"))); break;
            case "Turu sil":
                Tour tour = tours.GetById(Number("Turun ID-si"));
                if (Confirm($"{tour.Name} turu silinsin?"))
                {
                    tours.Delete(tour.Id);
                    Success("Tur silindi.");
                }
                break;
            case "En cox rezervasiya olunan turlar":
                var results = tours.GetMostBookedTours(Number("Gosterilecek tur sayi"));
                Forms.Pages(results, new[] { "Tur", "Rezervasiya olunan yerler" },
                    t => new[] { Markup.Escape(t.Name), t.BookedSeats.ToString() });
                break;
        }
    }

    private void ListTours(IReadOnlyList<Tour> items)
    {
        Forms.Pages(items, new[] { "ID", "Tur", "Istiqamet", "Tarix", "AZN", "Bos yer / Umumi tutum" }, t =>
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
        AnsiConsole.MarkupLine($"Doluluq  [aqua]{new string('█', blocks)}[/][grey]{new string('░', 20 - blocks)}[/] {ratio:P0}");
    }

    private void Filter()
    {
        Console.WriteLine("Filtri kecmek ucun Enter duymesini basin.");
        TourFilterDto filter = new TourFilterDto
        {
            Destination = Read("Istiqamet"),
            MinPrice = Forms.Price("Minimum qiymet", true),
            MaxPrice = Forms.Price("Maksimum qiymet", true),
            From = Forms.Date("Baslangic tarixi", true),
            To = Forms.Date("Son tarix", true),
            Direction = Forms.Direction("qiymet")
        };
        ListTours(tours.FilterTours(filter));
    }

    private void Create()
    {
        Tour tour = new Tour
        {
            Name = Forms.TourName("Turun adi"),
            Destination = Read("Istiqamet"),
            StartDate = Forms.Date("Baslama tarixi")!.Value,
            Price = Forms.Price("Qiymet")!.Value,
            Capacity = Number("Tutum")
        };
        if (Confirm($"{tour.Name} turu yaradilsin? · {tour.Price:F2} AZN"))
            Success($"#{tours.Create(tour)} nomreli tur yaradildi.");
    }

    private void Edit(Tour tour)
    {
        Details(tour);
        switch (Choose("Deyisdirilecek saheni secin", "Ad", "Istiqamet", "Tarix", "Qiymet", "Tutum", "Geri"))
        {
            case "Ad": tour.Name = Forms.TourName("Yeni ad"); break;
            case "Istiqamet": tour.Destination = Read("Istiqamet"); break;
            case "Tarix": tour.StartDate = Forms.Date("Baslama tarixi")!.Value; break;
            case "Qiymet": tour.Price = Forms.Price("Qiymet")!.Value; break;
            case "Tutum": tour.Capacity = Number("Tutum"); break;
            default: return;
        }
        if (!Confirm("Deyisiklikler saxlanilsin?")) return;
        tours.Update(tour);
        Success("Tur yenilendi.");
    }
}
