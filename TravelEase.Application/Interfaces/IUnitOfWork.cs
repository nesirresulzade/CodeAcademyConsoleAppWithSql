using TravelEase.Application.Interfaces.Repositories;

namespace TravelEase.Application.Interfaces;

public interface IUnitOfWork
{
    ITourRepository Tours { get; }
    IBookingRepository Bookings { get; }
    IUserRepository Users { get; }

    // All repositories share one transaction. Commit on success and roll back on exception.
    void ExecuteInTransaction(Action operation);
}
