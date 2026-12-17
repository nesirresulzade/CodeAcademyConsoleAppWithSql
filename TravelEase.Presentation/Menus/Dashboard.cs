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
        bookings = new BookingMenu(bookingService, tourService,
            () => new BookingService(work, auth.Login("Elave yerler ucun basqa hesabla daxil olun")));
        reports = new Reports(tourService, bookingService);
    }

    public bool Show()
    {
        while (true)
        {
            Header(user.FullName);
            reports.Summary();
            string choice = Choose("Esas menyu", "Turlar", "Rezervasiyalar", "Statistika", "Profilim", "Hesabdan cix", "Proqramdan cix");
            if (choice == "Statistika")
            {
                Run(reports.Show);
                continue;
            }
            if (choice == "Rezervasiyalar")
            {
                bookings.Show();
                continue;
            }
            if (choice == "Turlar")
            {
                tours.Show();
                continue;
            }
            if (choice == "Hesabdan cix") return false;
            if (choice == "Proqramdan cix") return true;
            Run(() => auth.Profile(user));
        }
    }
}
