using Microsoft.EntityFrameworkCore;
using TravelEase.Application.Constans;
using TravelEase.Application.Interfaces.Repositories;
using TravelEase.Domain.Entities;
using TravelEase.Infrastructure.Data;

namespace TravelEase.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext db;

    public UserRepository(AppDbContext db)
    {
        this.db = db;
    }

    public int Create(User item)
    {
        db.Users.Add(item);
        db.SaveChanges();
        return item.Id;
    }

    public User? GetByEmail(string email)
    {
        return db.Users.AsNoTracking().SingleOrDefault(u => u.Email == email);
    }

    public void ChangePassword(int userId, string password)
    {
        int count = db.Users.Where(u => u.Id == userId)
            .ExecuteUpdate(update => update.SetProperty(u => u.Password, password));
        if (count == 0)
            throw new InvalidOperationException(Messages.UserNotFound);
    }
}
