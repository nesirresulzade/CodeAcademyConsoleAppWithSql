using TravelEase.Application.Constans;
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

    private string ReadRegistrationEmail()
    {
        while (true)
        {
            string email = ReadValid("E-poct", UserValidator.Email);
            if (!auth.IsEmailRegistered(email)) return email;
            Error(Messages.EmailAlreadyRegistered);
        }
    }

    public void Register()
    {
        Header("Hesab yarat · Legv etmek ucun /back yazin");
        string name = ReadValid("Ad ve soyad", UserValidator.FullName);
        string email = ReadRegistrationEmail();
        Console.WriteLine("Sifre en azi 8 simvoldan ibaret olmalidir: boyuk herf, kicik herf, reqem ve xususi simvol daxil edin.");
        string password = ReadValid("Sifre", UserValidator.Password);
        string confirmation = ReadValid("Sifreni tekrar daxil edin",
            input => UserValidator.PasswordConfirmation(password, input));

        auth.Register(name, email, password, confirmation);
        Success("Hesab yaradildi. Davam etmek ucun daxil olun.");
    }

    public User Login(string title = "Daxil ol")
    {
        Header($"{title} · Legv etmek ucun /back yazin");
        return auth.Login(Read("E-poct"), Read("Sifre"));
    }

    public void Profile(User user)
    {
        Header("Profilim");
        Console.WriteLine($"{user.FullName}  •  {user.Email}");
        if (Choose("Hesab", "Sifreni deyis", "Geri") == "Geri") return;
        auth.ChangePassword(user, Read("Cari sifre"), Read("Yeni sifre"), Read("Sifreni tekrar daxil edin"));
        Success("Sifre yenilendi.");
    }
}
