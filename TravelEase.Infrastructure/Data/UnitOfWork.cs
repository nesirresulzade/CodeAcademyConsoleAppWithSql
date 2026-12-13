using TravelEase.Application.Interfaces;
using TravelEase.Application.Interfaces.Repositories;
using TravelEase.Infrastructure.Repositories;

namespace TravelEase.Infrastructure.Data;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext db;

    public ITourRepository Tours { get; }
    public IBookingRepository Bookings { get; }
    public IUserRepository Users { get; }

    public UnitOfWork(AppDbContext db)
    {
        this.db = db;
        Tours = new TourRepository(db);
        Bookings = new BookingRepository(db);
        Users = new UserRepository(db);
    }

    public void ExecuteInTransaction(Action operation)
    {
        var transaction = db.Database.BeginTransaction();
        try
        {
            operation();
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
        finally
        {
            transaction.Dispose();
        }
    }
}
