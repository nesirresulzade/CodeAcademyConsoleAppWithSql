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

    public Dashboard(IUnitOfWork work, AuthMenu auth, User user)
    {
        this.auth = auth;
        this.user = user;
        bool admin = user.Role == UserRole.Admin;
        var tourService = new TourService(work, user);
        tours = new TourMenu(tourService, admin);
        bookings = new BookingMenu(new BookingService(work, user), tourService, admin);
    }

    public void Show()
    {
        while (true)
        {
            Header($"{user.FullName} · {user.Role}");
            string bookingLabel = user.Role == UserRole.Admin ? "Bookings" : "My bookings";
            string choice = Choose("Dashboard", "Tours", bookingLabel, "My profile", "Logout", "Exit");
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
            if (choice == "Logout") return;
            if (choice == "Exit") throw new EndOfStreamException();
            Run(() => auth.Profile(user));
        }
    }
}
