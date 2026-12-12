using TravelEase.Application.DTOs;
using TravelEase.Application.Enums;
using TravelEase.Application.Interfaces;
using TravelEase.Application.Interfaces.Repositories;
using TravelEase.Application.Services;
using TravelEase.Application.Validators;
using TravelEase.Domain.Entities;
using TravelEase.Domain.Enums;

if (args.Contains("--sql"))
    SqlChecks.Run();

void Check(bool condition, string name)
{
    if (!condition) throw new Exception(name);
    Console.WriteLine("PASS " + name);
}

void Reject<T>(Action action, string name) where T : Exception
{
    try { action(); }
    catch (T) { Console.WriteLine("PASS " + name); return; }
    throw new Exception(name);
}

Check(UserValidator.FullName(" Əli-Hüseyn  Əliyev ") == "Əli-Hüseyn Əliyev", "Name");
Check(UserValidator.Email(" A@Example.org ") == "a@example.org", "Email");
Reject<ArgumentException>(() => UserValidator.Email("a@domain"), "Invalid email");
Reject<ArgumentException>(() => UserValidator.Password("weak", "weak"), "Weak password");
Reject<ArgumentException>(() => UserValidator.Password("Example1!", "Example2!"), "Confirmation");
TourFilterDto tourFilter = new TourFilterDto
{
    MinPrice = 20,
    MaxPrice = 10
};
Check(tourFilter.Direction == SortDirection.Asc, "Default tour sorting");
Reject<ArgumentException>(() => FilterValidator.Validate(tourFilter), "Price range");

BookingFilterDto bookingFilter = new BookingFilterDto();
Check(bookingFilter.Status == null && bookingFilter.Direction == SortDirection.Asc, "Booking defaults");
bookingFilter.Direction = SortDirection.Desc;
FilterValidator.Validate(bookingFilter);

var store = new TestStore();
var service = new BookingService(store, new User { Id = 1 });
Reject<ArgumentException>(() => service.Create(1, "Əli Əliyev", 0), "Zero seats");
int id = service.Create(1, "Əli Əliyev", 5);
Check(store.GetAvailableSeats(1) == 3, "Three seats left");
Reject<InvalidOperationException>(() => service.Create(1, "Əli Əliyev", 4), "Overbooking");
Reject<InvalidOperationException>(() => service.Update(id, 2, "Əli Əliyev", 4), "Changing tours");
service.Update(id, 1, "Əli Əliyev", 8);
Check(store.GetAvailableSeats(1) == 0, "Reuse own seats");
var other = new BookingService(store, new User { Id = 2 });
Reject<InvalidOperationException>(() => other.CancelBooking(id), "Ownership");
service.CancelBooking(id);
service.CancelBooking(id);
Check(store.GetAvailableSeats(1) == 8 && store.Updates == 2, "Cancel once");

// One booking and two tours. Unused SQL operations deliberately fail.
class TestStore : IUnitOfWork, ITourRepository, IBookingRepository
{
    private Booking? saved;
    private bool inTransaction;
    public int Updates { get; private set; }
    public ITourRepository Tours => this;
    public IBookingRepository Bookings => this;
    public IUserRepository Users => throw new NotSupportedException();

    public void ExecuteInTransaction(Action operation)
    {
        inTransaction = true;
        try { operation(); }
        finally { inTransaction = false; }
    }

    public Tour GetForUpdate(int id)
    {
        if (!inTransaction) throw new Exception("Missing transaction");
        return new Tour { Id = id, Capacity = id == 1 ? 8 : 3, StartDate = DateOnly.MaxValue };
    }

    public int GetAvailableSeats(int id)
    {
        int reserved = saved?.TourId == id && saved.Status == BookingStatus.Active ? saved.SeatCount : 0;
        return (id == 1 ? 8 : 3) - reserved;
    }

    public int Create(Booking booking) { saved = booking; return 1; }
    public void Update(Booking booking) { saved = booking; Updates++; }
    Booking? IBookingRepository.GetForUpdate(int id) => saved;
    Booking? IBookingRepository.GetById(int id) => saved;
    public int Create(Tour tour) => throw new NotSupportedException();
    public Tour GetById(int id) => throw new NotSupportedException();
    public IReadOnlyList<Tour> GetAll() => throw new NotSupportedException();
    public void Delete(int id) => throw new NotSupportedException();
    public void Update(Tour tour) => throw new NotSupportedException();
    public IReadOnlyList<Tour> SearchTours(string key) => throw new NotSupportedException();
    public IReadOnlyList<Tour> FilterTours(TourFilterDto filter) => throw new NotSupportedException();
    public IReadOnlyList<TourStatisticsDto> GetMostBookedTours(int count) => throw new NotSupportedException();
    public IReadOnlyList<Booking> GetAll(int? owner) => throw new NotSupportedException();
    public IReadOnlyList<Booking> GetBookingsByTour(int tour, int? owner) => throw new NotSupportedException();
    public IReadOnlyList<Booking> SearchBookings(string name, int? owner) => throw new NotSupportedException();
    public IReadOnlyList<Booking> FilterBookings(BookingFilterDto filter, int? owner) => throw new NotSupportedException();
}
