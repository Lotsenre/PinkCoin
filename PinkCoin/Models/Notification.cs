namespace PinkCoin.Models;

public class Notification
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int? BudgetId { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public bool IsRead { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User User { get; set; } = null!;
    public Budget? Budget { get; set; }
}
