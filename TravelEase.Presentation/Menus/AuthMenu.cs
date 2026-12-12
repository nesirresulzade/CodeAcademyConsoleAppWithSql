using TravelEase.Application.Interfaces.Services;
using TravelEase.Application.Validators;
using TravelEase.Domain.Entities;
using static TravelEase.Presentation.Screen;

namespace TravelEase.Presentation;

public class AuthMenu
{
    private readonly IAuthService auth;

    public AuthMenu(IAuthService auth)
    {
        this.auth = auth;
    }

    private string ReadValid(string label, Func<string, string> validate)
    {
        while (true)
        {
            try { return validate(Read(label)); }
            catch (ArgumentException ex) { Error(ex.Message); }
        }
    }

    public void Register()
    {
        Header("Create account · /back to cancel");
        string name = ReadValid("Full name", UserValidator.FullName);
        string email = ReadValid("Email", UserValidator.Email);
        Console.WriteLine("8+ characters with uppercase, lowercase, digit and special character.");
        while (true)
        {
            string password = Read("Password");
            string confirmation = Read("Confirm password");
            try
            {
                auth.Register(name, email, password, confirmation);
                Success("Account created. Sign in to continue.");
                return;
            }
            catch (ArgumentException ex) { Error(ex.Message); }
        }
    }

    public User Login()
    {
        Header("Sign in · /back to cancel");
        return auth.Login(Read("Email"), Read("Password"));
    }

    public void Profile(User user)
    {
        Header("My profile");
        Console.WriteLine($"{user.FullName}  •  {user.Email}  •  {user.Role}");
        if (Choose("Account", "Change password", "Back") == "Back") return;
        auth.ChangePassword(user, Read("Current password"), Read("New password"), Read("Confirm password"));
        Success("Password updated.");
    }
}
