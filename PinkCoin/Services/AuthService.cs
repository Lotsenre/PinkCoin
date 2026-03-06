using Microsoft.EntityFrameworkCore;
using PinkCoin.Data;
using PinkCoin.Models;
using PinkCoin.Services.Interfaces;

namespace PinkCoin.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext _db;

    public AuthService(AppDbContext db) => _db = db;

    public async Task<User?> LoginAsync(string email, string password)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email);
        if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
            return null;
        return user;
    }

    public async Task<User> RegisterAsync(string username, string email, string password)
    {
        var user = new User
        {
            Username = username,
            Email = email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        // Create default categories for new user
        var defaultExpense = new[] { "Еда", "Транспорт", "ЖКХ", "Одежда", "Развлечения", "Здоровье", "Образование", "Связь" };
        var defaultIncome = new[] { "Зарплата", "Фриланс", "Подарок", "Кэшбэк", "Инвестиции" };
        var colors = new[] { "#FF8FAB", "#FFB3C6", "#FFDCE8", "#E882B4", "#C06090", "#FF6B8A", "#FF9EB5", "#FFD0DE" };

        int i = 0;
        foreach (var name in defaultExpense)
        {
            _db.Categories.Add(new Category
            {
                UserId = user.Id, Name = name, Type = "expense",
                Color = colors[i % colors.Length]
            });
            i++;
        }
        foreach (var name in defaultIncome)
        {
            _db.Categories.Add(new Category
            {
                UserId = user.Id, Name = name, Type = "income",
                Color = colors[i % colors.Length]
            });
            i++;
        }
        await _db.SaveChangesAsync();

        return user;
    }

    public async Task<bool> EmailExistsAsync(string email)
        => await _db.Users.AnyAsync(u => u.Email == email);

    public async Task<bool> UsernameExistsAsync(string username)
        => await _db.Users.AnyAsync(u => u.Username == username);

    public async Task ChangePasswordAsync(int userId, string oldPassword, string newPassword)
    {
        var user = await _db.Users.FindAsync(userId)
            ?? throw new InvalidOperationException("Пользователь не найден");
        if (!BCrypt.Net.BCrypt.Verify(oldPassword, user.PasswordHash))
            throw new InvalidOperationException("Неверный текущий пароль");
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
        user.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
    }

    public async Task UpdateProfileAsync(int userId, string username, string email)
    {
        var user = await _db.Users.FindAsync(userId)
            ?? throw new InvalidOperationException("Пользователь не найден");
        user.Username = username;
        user.Email = email;
        user.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
    }
}
