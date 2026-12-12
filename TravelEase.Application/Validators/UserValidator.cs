using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace TravelEase.Application.Validators;

public static class UserValidator
{
    public static string FullName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Ad və soyadı daxil edin.");

        name = Regex.Replace(name.Trim(), @"\s+", " ");
        if (name.Length > 150 || !name.Contains(' ') ||
            name.Split(' ').Any(part => !Regex.IsMatch(part, @"^\p{L}+([-’']\p{L}+)*$")))
            throw new ArgumentException("Ad və soyadı düzgün daxil edin.");
        return name;
    }

    public static string Email(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("E-poçtu daxil edin.");

        email = email.Trim().ToLowerInvariant();
        if (email.Length > 255 || !new EmailAddressAttribute().IsValid(email) ||
            email.Any(char.IsWhiteSpace) || email.Contains("..") || email.StartsWith('.') ||
            email.Contains(".@") || email.Contains("@.") || email.EndsWith('.') ||
            !email.Split('@')[1].Contains('.'))
            throw new ArgumentException("E-poçt formatı yanlışdır.");
        return email;
    }

    public static void Password(string password, string confirmation)
    {
        if (string.IsNullOrWhiteSpace(password))
            throw new ArgumentException("Şifrəni daxil edin.");
        if (password.Length < 8 || !password.Any(char.IsUpper) || !password.Any(char.IsLower) ||
            !password.Any(char.IsDigit) || !password.Any(c => char.IsPunctuation(c) || char.IsSymbol(c)))
            throw new ArgumentException("Şifrədə ən azı 8 simvol, böyük və kiçik hərf, rəqəm və xüsusi simvol olmalıdır.");
        if (string.IsNullOrWhiteSpace(confirmation))
            throw new ArgumentException("Şifrəni təkrar daxil edin.");
        if (password != confirmation)
            throw new ArgumentException("Şifrələr uyğun gəlmir.");
    }
}
