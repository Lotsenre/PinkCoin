using PinkCoin.Models;

namespace PinkCoin.Services.Interfaces;

public interface INotificationService
{
    Task<List<Notification>> GetNotificationsAsync(int userId);
    Task<int> GetUnreadCountAsync(int userId);
    Task MarkAsReadAsync(int notificationId);
    Task MarkAllAsReadAsync(int userId);
    Task DeleteNotificationAsync(int notificationId);
    Task CreateNotificationAsync(int userId, string type, string message, int? budgetId = null);
}
