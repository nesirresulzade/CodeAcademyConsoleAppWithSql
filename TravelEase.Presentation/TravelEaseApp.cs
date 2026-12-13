using TravelEase.Application.Services;
using TravelEase.Domain.Entities;
using TravelEase.Infrastructure.Data;

namespace TravelEase.Presentation;

public static class TravelEaseApp
{
    public static void Start()
    {
        AppDbContext db = new AppDbContext();
        try
        {
            UnitOfWork work = new UnitOfWork(db);
            AuthService service = new AuthService(work);
            AuthMenu auth = new AuthMenu(service);
            ShowWelcomeMenu(work, auth);
        }
        catch (EndOfStreamException)
        {
            Console.WriteLine("Input closed. Exiting TravelEase.");
        }
        finally
        {
            db.Dispose();
        }
    }

    private static void ShowWelcomeMenu(UnitOfWork work, AuthMenu auth)
    {
        bool exit = false;
        while (!exit)
        {
            Screen.Header("Explore. Book. Travel.");
            Console.WriteLine("Training app · Use test passwords only. Passwords are visible and saved as plain text.");
            string choice = Screen.Choose("Welcome", "Sign in", "Create account", "Exit");

            if (choice == "Exit")
                return;

            if (choice == "Create account")
            {
                Screen.Run(auth.Register);
                continue;
            }

            Screen.Run(() =>
            {
                User user = auth.Login();
                Dashboard dashboard = new Dashboard(work, auth, user);
                exit = dashboard.Show();
            }, pauseOnSuccess: false);
        }
    }
}
