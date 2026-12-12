using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using TravelEase.Application.DTOs;
using TravelEase.Application.Enums;
using TravelEase.Application.Services;
using TravelEase.Domain.Entities;
using TravelEase.Domain.Enums;
using TravelEase.Infrastructure.Data;
using TravelEase.Presentation;

internal static class SqlChecks
{
    private static void Check(bool ok, string name)
    {
        if (!ok) throw new Exception(name);
        Console.WriteLine("PASS SQL " + name);
    }

    public static void Run()
    {
        // Never migrate or reset the application database.
        string name = "TravelEase_Test_" + Guid.NewGuid().ToString("N");
        var connection = new SqlConnectionStringBuilder
        {
            DataSource = @"localhost\SQLEXPRESS",
            InitialCatalog = name,
            IntegratedSecurity = true,
            TrustServerCertificate = true
        };
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlServer(connection.ConnectionString).Options;
        using var db = new AppDbContext(options);
        if (db.Database.GetDbConnection().Database != name || db.Database.CanConnect())
            throw new InvalidOperationException("Expected a new test database.");

        try
        {
            db.Database.Migrate();
            var work = new UnitOfWork(db);
            var auth = new AuthService(work);
            auth.Register("Əli Əliyev", "test@example.org", "Example1!", "Example1!");
            var user = auth.Login("TEST@example.org", "Example1!");
            auth.ChangePassword(user, "Example1!", "Example2!", "Example2!");
            Check(auth.Login(user.Email, "Example2!").Id == user.Id, "login and password change");
            var tours = new TourService(work);
            var bookings = new BookingService(work, user);
            var today = DateOnly.FromDateTime(DateTime.Today);
            int id = tours.Create(new Tour { Name = "Qəbələ turu", Destination = "Qəbələ",
                Price = 50, Capacity = 10, StartDate = today.AddDays(5) });
            int second = tours.Create(new Tour { Name = "Şəki turu", Destination = "Şəki",
                Price = 90, Capacity = 5, StartDate = today.AddDays(7) });
            Check(tours.SearchTours("Qəb").Count == 1 && tours.GetAvailableSeats(id) == 10, "partial search and empty tour");
            Check(tours.FilterTours(new TourFilterDto { MinPrice = 50, MaxPrice = 90,
                From = today, Direction = SortDirection.Desc })[0].Id == second, "price sorting");
            int first = bookings.Create(id, "Əli Əliyev", 7);
            int other = bookings.Create(id, "Aysel Əliyeva", 2);
            bookings.Update(first, id, "Əli Əliyev", 8);
            Check(tours.GetAvailableSeats(id) == 0 && tours.GetMostBookedTours(1)[0].BookedSeats == 10, "active sum");
            Check(bookings.FilterBookings(new BookingFilterDto { From = today, To = today,
                Status = BookingStatus.Active })[0].Id == other, "inclusive date and seat order");
            Check(bookings.SearchBookings("Ays").Count == 1 && work.Bookings.GetAll().Count == 2, "search and shared list");
            bookings.CancelBooking(other);
            bookings.CancelBooking(other);
            Check(tours.GetAvailableSeats(id) == 2 && bookings.GetBookingsByTour(id).Count == 2, "cancel and keep history");

            try
            {
                work.ExecuteInTransaction(() =>
                {
                    work.Bookings.Delete(first);
                    throw new ApplicationException("rollback");
                });
            }
            catch (ApplicationException) { }
            Check(bookings.GetById(first).SeatCount == 8, "rollback");

            bool Reserve()
            {
                using var separate = new AppDbContext(options);
                try
                {
                    new BookingService(new UnitOfWork(separate), user).Create(id, "Əli Əliyev", 2);
                    return true;
                }
                catch (InvalidOperationException ex) when (ex.Message == "Kifayət qədər boş yer yoxdur.")
                {
                    return false;
                }
            }
            var results = Task.WhenAll(Task.Run(Reserve), Task.Run(Reserve)).GetAwaiter().GetResult();
            Check(results.Count(success => success) == 1 && tours.GetAvailableSeats(id) == 0, "concurrent booking");

            bookings.Delete(other);
            var tour = tours.GetById(second);
            tour.Price = 100;
            tours.Update(tour);
            Check(tours.GetById(second).Price == 100, "update price");
            tours.Delete(second);
            Check(tours.GetAll().Count == 1 && work.Bookings.GetById(other) == null, "delete");
            if (Console.IsInputRedirected)
                CheckMenus(work, today.AddDays(8));
        }
        finally
        {
            db.Database.EnsureDeleted();
        }
    }

    private static void CheckMenus(UnitOfWork work, DateOnly date)
    {
        var original = Console.In;
        var auth = new AuthMenu(new AuthService(work));
        try
        {
            Console.SetIn(new StringReader("Test User\nmenu@example.org\nExample1!\nExample1!\nmenu@example.org\nExample1!\n"));
            auth.Register();
            var user = auth.Login();
            var dashboard = new Dashboard(work, auth, user);
            Console.SetIn(new StringReader($"1\n1\nBakı [test]\nBakı\n{date:dd.MM.yyyy}\n35\n10\n2\n10\n3\n3\n5\n"));
            dashboard.Show();
            int id = work.Tours.SearchTours("Bakı").Single().Id;

            Console.SetIn(new StringReader($"1\n2\n3\n{id}\n4\n{id}\n4\n45\n2\n6\nBakı\n7\n\n\n\n\n\n1\n8\n{id}\n9\n2\n10\n2\n1\n1\nTest User\n3\n2\n10\n5\n"));
            dashboard.Show();
            int bookingId = work.Bookings.GetBookingsByTour(id).Single().Id;
            Check(work.Tours.GetById(id)!.Price == 45 && work.Tours.GetAvailableSeats(id) == 7,
                "new account creates and updates a tour and books seats");

            var second = new AuthService(work).Login("test@example.org", "Example2!");
            var shared = new Dashboard(work, auth, second);
            Console.SetIn(new StringReader($"2\n2\n3\n{bookingId}\n4\n{bookingId}\n2\n4\n2\n6\n{id}\n7\nTest\n8\n1\n\n\n1\n10\n5\n"));
            shared.Show();
            Check(work.Tours.GetAvailableSeats(id) == 6, "another account updates the booking");
            Console.SetIn(new StringReader($"2\n9\n{bookingId}\n2\n10\n5\n"));
            shared.Show();
            Check(work.Bookings.GetById(bookingId)!.Status == BookingStatus.Cancelled, "shared cancellation");
            Console.SetIn(new StringReader($"2\n5\n{bookingId}\n2\n10\n1\n5\n{id}\n2\n10\n5\n"));
            shared.Show();
            Check(work.Bookings.GetById(bookingId) == null && work.Tours.GetById(id) == null, "shared deletion via menus");
        }
        finally
        {
            Console.SetIn(original);
        }
    }
}
