using Microsoft.EntityFrameworkCore;
using PinkCoin.Data;
using PinkCoin.Models;
using PinkCoin.Services.Interfaces;

namespace PinkCoin.Services;

public class RecurringService : IRecurringService
{
    private readonly AppDbContext _db;
    private readonly ITransactionService _transactionService;
    private readonly INotificationService _notificationService;

    public RecurringService(AppDbContext db, ITransactionService transactionService,
        INotificationService notificationService)
    {
        _db = db;
        _transactionService = transactionService;
        _notificationService = notificationService;
    }

    public async Task<List<RecurringTransaction>> GetRecurringAsync(int userId)
        => await _db.RecurringTransactions
            .Include(r => r.Account)
            .Include(r => r.Category)
            .Where(r => r.UserId == userId)
            .OrderBy(r => r.NextDate)
            .ToListAsync();

    public async Task<RecurringTransaction> CreateRecurringAsync(RecurringTransaction recurring)
    {
        recurring.CreatedAt = DateTime.UtcNow;
        _db.RecurringTransactions.Add(recurring);
        await _db.SaveChangesAsync();
        return recurring;
    }

    public async Task<RecurringTransaction> UpdateRecurringAsync(RecurringTransaction recurring)
    {
        _db.RecurringTransactions.Update(recurring);
        await _db.SaveChangesAsync();
        return recurring;
    }

    public async Task DeleteRecurringAsync(int recurringId)
    {
        var r = await _db.RecurringTransactions.FindAsync(recurringId);
        if (r != null)
        {
            _db.RecurringTransactions.Remove(r);
            await _db.SaveChangesAsync();
        }
    }

    public async Task ToggleActiveAsync(int recurringId)
    {
        var r = await _db.RecurringTransactions.FindAsync(recurringId);
        if (r != null)
        {
            r.IsActive = !r.IsActive;
            await _db.SaveChangesAsync();
        }
    }

    public async Task ProcessDueRecurringAsync(int userId)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var dueItems = await _db.RecurringTransactions
            .Where(r => r.UserId == userId && r.IsActive && r.NextDate <= today)
            .ToListAsync();

        foreach (var r in dueItems)
        {
            // Create transaction for each due date
            while (r.NextDate <= today)
            {
                await _transactionService.CreateTransactionAsync(new Transaction
                {
                    AccountId = r.AccountId,
                    CategoryId = r.CategoryId,
                    Type = r.Type,
                    Amount = r.Amount,
                    Description = r.Description,
                    TransactionDate = r.NextDate
                });

                // Advance next date
                r.NextDate = r.Frequency switch
                {
                    "daily" => r.NextDate.AddDays(1),
                    "weekly" => r.NextDate.AddDays(7),
                    "monthly" => r.NextDate.AddMonths(1),
                    "yearly" => r.NextDate.AddYears(1),
                    _ => r.NextDate.AddMonths(1)
                };
            }

            await _notificationService.CreateNotificationAsync(userId, "recurring_due",
                $"Регулярная операция «{r.Description}» выполнена автоматически");
        }

        await _db.SaveChangesAsync();
    }
}
