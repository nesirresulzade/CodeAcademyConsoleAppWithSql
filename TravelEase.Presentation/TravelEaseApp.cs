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
            Console.WriteLine("Melumat girisi baglandi. TravelEase baglanir.");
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
            Screen.Header("Kesf et. Rezervasiya et. Seyahet et.");
            Console.WriteLine("Telim tetbiqi · Yalniz sinaq sifrelerinden istifade edin. Sifreler gorunur ve aciq metn kimi saxlanilir.");
            string choice = Screen.Choose("Xos gelmisiniz", "Daxil ol", "Hesab yarat", "Proqramdan cix");

            if (choice == "Proqramdan cix")
                return;

            if (choice == "Hesab yarat")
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
