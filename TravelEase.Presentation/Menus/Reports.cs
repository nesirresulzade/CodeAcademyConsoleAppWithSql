using Spectre.Console;
using TravelEase.Application.Interfaces.Services;
using TravelEase.Domain.Enums;
using static TravelEase.Presentation.Screen;

namespace TravelEase.Presentation;

public class Reports
{
    private readonly ITourService tours;
    private readonly IBookingService bookings;

    public Reports(ITourService tours, IBookingService bookings)
    {
        this.tours = tours;
        this.bookings = bookings;
    }

    public void Summary(bool admin)
    {
        var items = bookings.GetAll();
        int active = items.Count(b => b.Status == BookingStatus.Active);
        var table = new Table().RoundedBorder();
        if (admin) table.AddColumn("Tours");
        table.AddColumn(admin ? "Bookings" : "My bookings");
        table.AddColumn("[green]Active[/]");
        table.AddColumn("[red]Cancelled[/]");
        table.AddColumn("Reserved seats");
        var values = new List<string>();
        if (admin) values.Add(tours.GetAll().Count.ToString());
        values.Add(items.Count.ToString());
        values.Add(active.ToString());
        values.Add((items.Count - active).ToString());
        values.Add(items.Where(b => b.Status == BookingStatus.Active).Sum(b => (long)b.SeatCount).ToString());
        table.AddRow(values.ToArray());
        AnsiConsole.Write(table);
    }

    public void Show()
    {
        Header("Statistics");
        Summary(true);
        var results = tours.GetMostBookedTours(Number("Most booked tours · top count"));
        if (results.Count == 0 || results[0].BookedSeats == 0)
        {
            Console.WriteLine("No active seats booked yet.");
            return;
        }

        foreach (var item in results)
        {
            int size = (int)Math.Round(24.0 * item.BookedSeats / results[0].BookedSeats);
            AnsiConsole.MarkupLine($"[aqua]{new string('█', size)}[/] {item.BookedSeats}  {Markup.Escape(item.Name)}");
        }
    }
}
