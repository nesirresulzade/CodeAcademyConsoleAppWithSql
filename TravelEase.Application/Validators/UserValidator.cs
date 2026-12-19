using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using TravelEase.Application.Constans;

namespace TravelEase.Application.Validators;

public static class UserValidator
{
    public static string FullName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException(Messages.FullNameRequired);

        name = Regex.Replace(name.Trim(), @"\s+", " ");
        if (name.Length > 150 || !name.Contains(' ') ||
            name.Split(' ').Any(part => !Regex.IsMatch(part, @"^\p{L}+([-’']\p{L}+)*$")))
            throw new ArgumentException(Messages.InvalidFullName);
        return name;
    }

    public static string Email(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException(Messages.EmailRequired);

        email = email.Trim();
        if (email.Length > 255 || !new EmailAddressAttribute().IsValid(email) ||
            email.Any(char.IsWhiteSpace) || email.Contains("..") || email.StartsWith('.') ||
            email.Contains(".@") || email.Contains("@.") || email.EndsWith('.') ||
            !email.Split('@')[1].Contains('.'))
            throw new ArgumentException(Messages.InvalidEmail);
        return email;
    }

    public static string Password(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
            throw new ArgumentException(Messages.PasswordRequired);
        if (password.Length < 8 || !password.Any(char.IsUpper) || !password.Any(char.IsLower) ||
            !password.Any(char.IsDigit) || !password.Any(c => char.IsPunctuation(c) || char.IsSymbol(c)))
            throw new ArgumentException(Messages.InvalidPassword);
        return password;
    }

    public static string PasswordConfirmation(string password, string confirmation)
    {
        if (string.IsNullOrWhiteSpace(confirmation))
            throw new ArgumentException(Messages.PasswordConfirmationRequired);
        if (password != confirmation)
            throw new ArgumentException(Messages.PasswordMismatch);
        return confirmation;
    }

    public static void Password(string password, string confirmation)
    {
        Password(password);
        PasswordConfirmation(password, confirmation);
    }
}
