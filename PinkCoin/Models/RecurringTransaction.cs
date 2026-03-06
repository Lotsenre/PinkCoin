namespace PinkCoin.Models;

public class RecurringTransaction
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int AccountId { get; set; }
    public int CategoryId { get; set; }
    public string Type { get; set; } = "expense";
    public decimal Amount { get; set; }
    public string? Description { get; set; }
    public string Frequency { get; set; } = "monthly";
    public short? DayOfMonth { get; set; }
    public DateOnly NextDate { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User User { get; set; } = null!;
    public Account Account { get; set; } = null!;
    public Category Category { get; set; } = null!;
}
