using TravelEase.Application.Interfaces;
using TravelEase.Application.Services;
using TravelEase.Domain.Enums;
using TravelEase.Domain.Entities;
using static TravelEase.Presentation.Screen;

namespace TravelEase.Presentation;

public class Dashboard
{
    private readonly AuthMenu auth;
    private readonly User user;
    private readonly TourMenu tours;
    private readonly BookingMenu bookings;
    private readonly Reports reports;

    public Dashboard(IUnitOfWork work, AuthMenu auth, User user)
    {
        this.auth = auth;
        this.user = user;
        bool admin = user.Role == UserRole.Admin;
        var tourService = new TourService(work, user);
        tours = new TourMenu(tourService, admin);
        var bookingService = new BookingService(work, user);
        bookings = new BookingMenu(bookingService, tourService, admin);
        reports = new Reports(tourService, bookingService);
    }

    public bool Show()
    {
        while (true)
        {
            Header($"{user.FullName} · {user.Role}");
            bool admin = user.Role == UserRole.Admin;
            reports.Summary(admin);
            string bookingLabel = admin ? "Bookings" : "My bookings";
            var options = new List<string> { "Tours", bookingLabel };
            if (admin) options.Add("Statistics");
            options.AddRange(new[] { "My profile", "Logout", "Exit" });
            string choice = Choose("Dashboard", options.ToArray());
            if (choice == "Statistics")
            {
                Run(reports.Show);
                continue;
            }
            if (choice == bookingLabel)
            {
                bookings.Show();
                continue;
            }
            if (choice == "Tours")
            {
                tours.Show();
                continue;
            }
            if (choice == "Logout") return false;
            if (choice == "Exit") return true;
            Run(() => auth.Profile(user));
        }
    }
}
