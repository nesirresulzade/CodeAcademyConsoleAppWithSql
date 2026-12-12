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
    private readonly bool admin;

    public BookingMenu(IBookingService bookings, ITourService tours, bool admin)
    {
        this.bookings = bookings;
        this.tours = tours;
        this.admin = admin;
    }

    public void Show()
    {
        var options = new List<string>
        {
            "List", "Book a tour", "Details", "Edit", "Cancel booking", "By tour", "Search", "Filter"
        };
        if (admin) options.Add("Delete permanently");
        options.Add("Back");

        while (true)
        {
            Header("Bookings · /back cancels input");
            string choice = Choose("Bookings", options.ToArray());
            if (choice == "Back") return;
            Run(() => Execute(choice));
        }
    }

    private void Execute(string choice)
    {
        switch (choice)
        {
            case "List": ListBookings(bookings.GetAll()); break;
            case "Book a tour": Create(); break;
            case "Details": ListBookings(new[] { SelectBooking() }); break;
            case "Edit": Edit(SelectBooking()); break;
            case "Cancel booking": Cancel(SelectBooking()); break;
            case "By tour": ListBookings(bookings.GetBookingsByTour(Number("Tour ID"))); break;
            case "Search": ListBookings(bookings.SearchBookings(Read("Customer name"))); break;
            case "Filter": Filter(); break;
            case "Delete permanently":
                Booking item = SelectBooking();
                if (Confirm($"Permanently delete #{item.Id} for {item.CustomerName}?"))
                {
                    bookings.Delete(item.Id);
                    Success("Booking deleted.");
                }
                break;
        }
    }

    private Booking SelectBooking()
    {
        return bookings.GetById(Number("Booking ID"));
    }

    private void ListBookings(IReadOnlyList<Booking> items)
    {
        var names = tours.GetAll().ToDictionary(t => t.Id, t => t.Name);
        Forms.Pages(items, new[] { "ID", "Customer", "Tour", "Seats", "Status", "Created" }, b =>
        {
            string color = b.Status == BookingStatus.Active ? "green" : "red";
            return new[] { b.Id.ToString(), Markup.Escape(b.CustomerName),
                Markup.Escape(names.GetValueOrDefault(b.TourId, $"#{b.TourId}")),
                b.SeatCount.ToString(), $"[{color}]{b.Status}[/]", b.CreatedAt.ToString("dd.MM.yyyy HH:mm") };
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
            string label = $"#{tour.Id} {tour.Name} · {tour.Destination} · {tour.StartDate:dd.MM.yyyy} · {tour.Price:F2} AZN · {free} free";
            options.Add(label, tour);
        }
        if (options.Count == 0)
            throw new InvalidOperationException("No upcoming tours with free seats.");

        string selected = Choose("Select a tour", options.Keys.Append("Back").ToArray());
        if (selected == "Back") throw new OperationCanceledException();
        return options[selected];
    }

    private void Create()
    {
        Tour tour = SelectTour();
        string name = Read("Customer full name");
        int seats = Number("Seats", tours.GetAvailableSeats(tour.Id));
        if (!Confirm($"Book {tour.Name} for {name} · {seats} seats · {seats * tour.Price:F2} AZN?")) return;
        int id = bookings.Create(tour.Id, name, seats);
        Success($"Booking #{id} created. Remaining seats: {tours.GetAvailableSeats(tour.Id)}");
    }

    private void Edit(Booking item)
    {
        if (item.Status != BookingStatus.Active)
            throw new InvalidOperationException("This booking was cancelled.");
        ListBookings(new[] { item });
        switch (Choose("Edit field", "Customer", "Seats", "Tour", "Back"))
        {
            case "Customer": item.CustomerName = Read("Customer full name"); break;
            case "Seats": item.SeatCount = Number("New seat count"); break;
            case "Tour": item.TourId = SelectTour().Id; break;
            default: return;
        }
        if (!Confirm("Save changes?")) return;
        bookings.Update(item.Id, item.TourId, item.CustomerName, item.SeatCount);
        Success("Booking updated.");
    }

    private void Cancel(Booking item)
    {
        if (item.Status == BookingStatus.Cancelled)
        {
            Console.WriteLine("This booking was already cancelled.");
            return;
        }
        if (!Confirm($"Cancel #{item.Id} for {item.CustomerName} and release {item.SeatCount} seats?")) return;
        bookings.CancelBooking(item.Id);
        Success($"Booking cancelled. Available seats: {tours.GetAvailableSeats(item.TourId)}");
    }

    private void Filter()
    {
        string status = Choose("Status", "All", "Active", "Cancelled");
        BookingFilterDto filter = new BookingFilterDto();
        if (status == "Active") filter.Status = BookingStatus.Active;
        if (status == "Cancelled") filter.Status = BookingStatus.Cancelled;
        Console.WriteLine("Press Enter to skip dates.");
        filter.From = Forms.Date("Created from", true);
        filter.To = Forms.Date("Created to", true);
        filter.Direction = Forms.Direction("seats");
        ListBookings(bookings.FilterBookings(filter));
    }
}
