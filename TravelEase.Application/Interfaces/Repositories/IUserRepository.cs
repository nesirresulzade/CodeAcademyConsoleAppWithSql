using TravelEase.Domain.Entities;

namespace TravelEase.Application.Interfaces.Repositories;

public interface IUserRepository
{
    int Create(User user);
    User? GetByEmail(string email);
    void ChangePassword(int userId, string password);
}
