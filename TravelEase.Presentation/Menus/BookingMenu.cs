using TravelEase.Application.Constans;
using Spectre.Console;
using TravelEase.Application.DTOs;
using TravelEase.Application.Interfaces.Services;
using TravelEase.Domain.Entities;
using TravelEase.Domain.Enums;
using static TravelEase.Presentation.Screen;

namespace TravelEase.Presentation;

public class BookingMenu
{
    private readonly IBookingService bookings;
    private readonly ITourService tours;

    public BookingMenu(IBookingService bookings, ITourService tours)
    {
        this.bookings = bookings;
        this.tours = tours;
    }

    public void Show()
    {
        string[] options =
        {
            "Rezervasiya yarat", "Butun rezervasiyalar", "ID ile rezervasiya tap", "Rezervasiyani yenile", "Rezervasiyani hemiselik sil",
            "Tura gore rezervasiyalar", "Rezervasiya axtar", "Rezervasiyalari filtrele", "Rezervasiyani legv et", "Geri"
        };

        while (true)
        {
            Header("Rezervasiyalar · Legv etmek ucun /back yazin");
            string choice = Choose("Rezervasiyalar", options);
            if (choice == "Geri") return;
            Run(() => Execute(choice));
        }
    }

    private void Execute(string choice)
    {
        switch (choice)
        {
            case "Butun rezervasiyalar": ListBookings(bookings.GetAll()); break;
            case "Rezervasiya yarat": Create(); break;
            case "ID ile rezervasiya tap": ListBookings(new[] { SelectBooking() }); break;
            case "Rezervasiyani yenile": Edit(SelectBooking()); break;
            case "Rezervasiyani legv et": Cancel(SelectBooking()); break;
            case "Tura gore rezervasiyalar": ListBookings(bookings.GetBookingsByTour(Number("Turun ID-si"))); break;
            case "Rezervasiya axtar": ListBookings(bookings.SearchBookings(Read("Musterinin adi"))); break;
            case "Rezervasiyalari filtrele": Filter(); break;
            case "Rezervasiyani hemiselik sil":
                Booking item = SelectBooking();
                if (Confirm($"{item.CustomerName} ucun #{item.Id} nomreli rezervasiya hemiselik silinsin?"))
                {
                    bookings.Delete(item.Id);
                    Success("Rezervasiya silindi.");
                }
                break;
        }
    }

    private Booking SelectBooking()
    {
        return bookings.GetById(Number("Rezervasiyanin ID-si"));
    }

    private void ListBookings(IReadOnlyList<Booking> items)
    {
        var names = tours.GetAll().ToDictionary(t => t.Id, t => t.Name);
        Forms.Pages(items, new[] { "ID", "Musteri", "Tour", "Yer sayi", "Status", "Yaradilma tarixi" }, b =>
        {
            string color = b.Status == BookingStatus.Active ? "green" : "red";
            return new[] { b.Id.ToString(), Markup.Escape(b.CustomerName),
                Markup.Escape(names.GetValueOrDefault(b.TourId, $"#{b.TourId}")),
                b.SeatCount.ToString(), $"[{color}]{(b.Status == BookingStatus.Active ? "Aktiv" : b.Status == BookingStatus.Cancelled ? "Legv edilib" : b.Status.ToString())}[/]", b.CreatedAt.ToString("dd.MM.yyyy HH:mm") };
        });
    }

    private Tour SelectTour()
    {
        var options = new Dictionary<string, Tour>();
        foreach (Tour tour in tours.GetAll())
        {
            if (tour.StartDate < DateOnly.FromDateTime(DateTime.Today)) continue;
            int free = tours.GetAvailableSeats(tour.Id);
            if (free <= 0) continue;
            string label = $"#{tour.Id} {tour.Name} · {tour.Destination} · {tour.StartDate:dd.MM.yyyy} · {tour.Price:F2} AZN · {free} bos yer";
            options.Add(label, tour);
        }
        if (options.Count == 0)
            throw new InvalidOperationException(Messages.NoUpcomingToursWithFreeSeats);

        string selected = Choose("Tur secin", options.Keys.Append("Geri").ToArray());
        if (selected == "Geri") throw new OperationCanceledException();
        return options[selected];
    }

    private void Create()
    {
        Tour tour = SelectTour();
        string name = Read("Musterinin adi ve soyadi");
        int seats = Number("Yer sayi", tours.GetAvailableSeats(tour.Id));
        if (!Confirm($"{name} ucun {tour.Name} turu rezervasiya edilsin? · {seats} yer · {seats * tour.Price:F2} AZN")) return;
        int id = bookings.Create(tour.Id, name, seats);
        Success($"Rezervasiya #{id} yaradildi. Qalan bos yerler: {tours.GetAvailableSeats(tour.Id)}");
    }

    private void Edit(Booking item)
    {
        if (item.Status != BookingStatus.Active)
            throw new InvalidOperationException(Messages.BookingWasCanceled);
        ListBookings(new[] { item });
        switch (Choose("Deyisdirilecek saheni secin", "Musteri", "Yer sayi", "Tour", "Geri"))
        {
            case "Musteri": item.CustomerName = Read("Musterinin adi ve soyadi"); break;
            case "Yer sayi": item.SeatCount = Number("Yeni yer sayi"); break;
            case "Tour": item.TourId = SelectTour().Id; break;
            default: return;
        }
        if (!Confirm("Deyisiklikler saxlanilsin?")) return;
        bookings.Update(item.Id, item.TourId, item.CustomerName, item.SeatCount);
        Success("Rezervasiya yenilendi.");
    }

    private void Cancel(Booking item)
    {
        if (item.Status == BookingStatus.Cancelled)
        {
            Console.WriteLine(Messages.BookingAlreadyCanceled);
            return;
        }
        if (!Confirm($"{item.CustomerName} ucun #{item.Id} nomreli rezervasiya legv edilsin ve {item.SeatCount} yer bosaldilsin?")) return;
        bookings.CancelBooking(item.Id);
        Success($"Rezervasiya legv edildi. Bos yerler: {tours.GetAvailableSeats(item.TourId)}");
    }

    private void Filter()
    {
        string status = Choose("Status", "Hamisi", "Aktiv", "Legv edilib");
        BookingFilterDto filter = new BookingFilterDto();
        if (status == "Aktiv") filter.Status = BookingStatus.Active;
        if (status == "Legv edilib") filter.Status = BookingStatus.Cancelled;
        Console.WriteLine("Tarixleri kecmek ucun Enter duymesini basin.");
        filter.From = Forms.Date("Yaradilma tarixi (baslangic)", true);
        filter.To = Forms.Date("Yaradilma tarixi (son)", true);
        filter.Direction = Forms.Direction("yer sayi");
        ListBookings(bookings.FilterBookings(filter));
    }
}
