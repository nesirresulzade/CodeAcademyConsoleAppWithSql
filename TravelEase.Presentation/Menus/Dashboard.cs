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

    public Dashboard(IUnitOfWork work, AuthMenu auth, User user)
    {
        this.auth = auth;
        this.user = user;
        tours = new TourMenu(new TourService(work, user), user.Role == UserRole.Admin);
    }

    public void Show()
    {
        while (true)
        {
            Header($"{user.FullName} · {user.Role}");
            string choice = Choose("Dashboard", "Tours", "My profile", "Logout", "Exit");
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
