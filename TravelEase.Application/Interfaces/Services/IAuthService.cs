using TravelEase.Domain.Entities;
using TravelEase.Domain.Enums;
using TravelEase.Application.DTOs;

namespace TravelEase.Application.Interfaces.Services;

public interface IAuthService
{
    bool IsEmailRegistered(string email);
    int Register(string fullName, string email, string password, string confirmation);
    User Login(string email, string password);
    void ChangePassword(User currentUser, string oldPassword, string password, string confirmation);
}
