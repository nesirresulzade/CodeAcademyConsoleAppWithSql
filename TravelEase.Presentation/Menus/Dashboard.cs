using TravelEase.Application.Interfaces;
using TravelEase.Application.Services;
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
        var tourService = new TourService(work);
        tours = new TourMenu(tourService);
        var bookingService = new BookingService(work, user);
        bookings = new BookingMenu(bookingService, tourService);
        reports = new Reports(tourService, bookingService);
    }

    public bool Show()
    {
        while (true)
        {
            Header(user.FullName);
            reports.Summary();
            string choice = Choose("Dashboard", "Tours", "Bookings", "Statistics", "My profile", "Logout", "Exit");
            if (choice == "Statistics")
            {
                Run(reports.Show);
                continue;
            }
            if (choice == "Bookings")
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
