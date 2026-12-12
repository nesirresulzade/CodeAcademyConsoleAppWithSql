using System.Text;
using TravelEase.Application.Services;
using TravelEase.Infrastructure.Data;
using TravelEase.Presentation;
using static TravelEase.Presentation.Screen;

Console.OutputEncoding = Encoding.UTF8;

using var db = new AppDbContext();
var work = new UnitOfWork(db);
var auth = new AuthMenu(new AuthService(work));

try
{
    while (true)
    {
        Header("Explore. Book. Travel.");
        Console.WriteLine("Training app · Use test passwords only. Passwords are visible and saved as plain text.");
        string choice = Choose("Welcome", "Sign in", "Create account", "Exit");
        if (choice == "Exit") break;
        if (choice == "Create account")
            Run(auth.Register);
        else
        {
            bool exit = false;
            Run(() => exit = new Dashboard(work, auth, auth.Login()).Show(), false);
            if (exit) break;
        }
    }
}
catch (EndOfStreamException) { }
