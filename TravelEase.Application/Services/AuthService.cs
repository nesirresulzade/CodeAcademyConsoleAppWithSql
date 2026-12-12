using TravelEase.Domain.Entities;
using TravelEase.Domain.Enums;
using TravelEase.Application.DTOs;

using TravelEase.Application.Interfaces;
using TravelEase.Application.Validators;
using TravelEase.Application.Interfaces.Services;

namespace TravelEase.Application.Services;

public class AuthService(IUnitOfWork work) : IAuthService
{
    public int Register(string fullName, string email, string password, string confirmation)
    {
        fullName = UserValidator.FullName(fullName);
        email = UserValidator.Email(email);
        UserValidator.Password(password, confirmation);
        if (work.Users.GetByEmail(email) != null)
            throw new InvalidOperationException("Bu e-poçt artıq qeydiyyatdan keçib.");

        return work.Users.Create(new User { FullName = fullName, Email = email, Password = password });
    }

    public User Login(string email, string password)
    {
        var user = work.Users.GetByEmail(email.Trim().ToLowerInvariant());
        if (user == null || user.Password != password)
            throw new UnauthorizedAccessException("E-poçt və ya şifrə yanlışdır");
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
