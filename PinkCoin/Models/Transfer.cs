namespace PinkCoin.Models;

public class Transfer
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int FromAccountId { get; set; }
    public int ToAccountId { get; set; }
    public decimal Amount { get; set; }
    public string? Description { get; set; }
    public DateOnly TransferDate { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User User { get; set; } = null!;
    public Account FromAccount { get; set; } = null!;
    public Account ToAccount { get; set; } = null!;
}
