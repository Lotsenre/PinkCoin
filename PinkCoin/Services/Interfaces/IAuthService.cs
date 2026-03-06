using PinkCoin.Models;

namespace PinkCoin.Services.Interfaces;

public interface IAuthService
{
    Task<User?> LoginAsync(string email, string password);
    Task<User> RegisterAsync(string username, string email, string password);
    Task<bool> EmailExistsAsync(string email);
    Task<bool> UsernameExistsAsync(string username);
    Task ChangePasswordAsync(int userId, string oldPassword, string newPassword);
    Task UpdateProfileAsync(int userId, string username, string email);
}
