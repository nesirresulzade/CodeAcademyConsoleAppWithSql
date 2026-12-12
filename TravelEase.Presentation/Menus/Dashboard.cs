using TravelEase.Application.Interfaces;
using TravelEase.Domain.Entities;
using static TravelEase.Presentation.Screen;

namespace TravelEase.Presentation;

public class Dashboard
{
    private readonly AuthMenu auth;
    private readonly User user;

    public Dashboard(IUnitOfWork work, AuthMenu auth, User user)
    {
        this.auth = auth;
        this.user = user;
    }

    public void Show()
    {
        while (true)
        {
            Header($"{user.FullName} · {user.Role}");
            string choice = Choose("Dashboard", "My profile", "Logout", "Exit");
            if (choice == "Logout") return;
            if (choice == "Exit") throw new EndOfStreamException();
            Run(() => auth.Profile(user));
        }
    }
}
