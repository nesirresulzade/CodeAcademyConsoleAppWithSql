using TravelEase.Domain.Entities;
using TravelEase.Domain.Enums;
using TravelEase.Application.DTOs;

using TravelEase.Application.Interfaces;
using TravelEase.Application.Validators;
using TravelEase.Application.Interfaces.Services;
using TravelEase.Application.Constans;
namespace TravelEase.Application.Services;

public class AuthService(IUnitOfWork work) : IAuthService
{
    public bool IsEmailRegistered(string email) => work.Users.GetByEmail(email) != null;

    public int Register(string fullName, string email, string password, string confirmation)
    {
        fullName = UserValidator.FullName(fullName);
        email = UserValidator.Email(email);
        UserValidator.Password(password, confirmation);
        if (IsEmailRegistered(email))
            throw new InvalidOperationException(Messages.EmailAlreadyRegistered);

        return work.Users.Create(new User { FullName = fullName, Email = email, Password = password });
    }

    public User Login(string email, string password)
    {
        var user = work.Users.GetByEmail(email);
        // SQL axtarışı böyük və kiçik hərfləri fərqləndirmir.
        if (user == null || !string.Equals(user.Email, email, StringComparison.Ordinal) || user.Password != password)
            throw new UnauthorizedAccessException(Messages.InvalidCredentials);
        return user;
    }

    public void ChangePassword(User currentUser, string oldPassword, string password, string confirmation)
    {
        var account = Login(currentUser.Email, oldPassword);
        UserValidator.Password(password, confirmation);
        work.Users.ChangePassword(account.Id, password);
        currentUser.Password = password;
    }
}
