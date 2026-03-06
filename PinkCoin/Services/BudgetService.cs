using Microsoft.EntityFrameworkCore;
using PinkCoin.Data;
using PinkCoin.Models;
using PinkCoin.Services.Interfaces;

namespace PinkCoin.Services;

public class BudgetService : IBudgetService
{
    private readonly AppDbContext _db;
    private readonly INotificationService _notifications;

    public BudgetService(AppDbContext db, INotificationService notifications)
    {
        _db = db;
        _notifications = notifications;
    }

    public async Task<List<Budget>> GetBudgetsAsync(int userId, int month, int year)
        => await _db.Budgets
            .Include(b => b.Category)
            .Where(b => b.UserId == userId && b.Month == month && b.Year == year)
            .OrderBy(b => b.Category.Name)
            .ToListAsync();

    public async Task<Budget> SetBudgetAsync(Budget budget)
    {
        var existing = await _db.Budgets.FirstOrDefaultAsync(b =>
            b.UserId == budget.UserId && b.CategoryId == budget.CategoryId
            && b.Month == budget.Month && b.Year == budget.Year);

        if (existing != null)
        {
            existing.LimitAmount = budget.LimitAmount;
            await _db.SaveChangesAsync();
            return existing;
        }

        budget.CreatedAt = DateTime.UtcNow;
        _db.Budgets.Add(budget);
        await _db.SaveChangesAsync();
        return budget;
    }

    public async Task DeleteBudgetAsync(int budgetId)
    {
        var budget = await _db.Budgets.FindAsync(budgetId);
        if (budget != null)
        {
            _db.Budgets.Remove(budget);
            await _db.SaveChangesAsync();
        }
    }

    public async Task CopyBudgetsFromPreviousMonthAsync(int userId, int month, int year)
    {
        int prevMonth = month == 1 ? 12 : month - 1;
        int prevYear = month == 1 ? year - 1 : year;

        var prev = await _db.Budgets
            .Where(b => b.UserId == userId && b.Month == prevMonth && b.Year == prevYear)
            .ToListAsync();

        foreach (var b in prev)
        {
            var exists = await _db.Budgets.AnyAsync(x =>
                x.UserId == userId && x.CategoryId == b.CategoryId
                && x.Month == (short)month && x.Year == (short)year);
            if (!exists)
            {
                _db.Budgets.Add(new Budget
                {
                    UserId = userId,
                    CategoryId = b.CategoryId,
                    LimitAmount = b.LimitAmount,
                    Month = (short)month,
                    Year = (short)year
                });
            }
        }
        await _db.SaveChangesAsync();
    }

    public async Task<Dictionary<int, decimal>> GetBudgetSpendingAsync(int userId, int month, int year)
        => await _db.Transactions
            .Include(t => t.Account)
            .Where(t => t.Account.UserId == userId && t.Type == "expense"
                && t.TransactionDate.Month == month && t.TransactionDate.Year == year)
            .GroupBy(t => t.CategoryId)
            .ToDictionaryAsync(g => g.Key, g => g.Sum(t => t.Amount));

    public async Task CheckBudgetWarningsAsync(int userId, int month, int year)
    {
        var budgets = await GetBudgetsAsync(userId, month, year);
        var spending = await GetBudgetSpendingAsync(userId, month, year);

        foreach (var budget in budgets)
        {
            if (!spending.TryGetValue(budget.CategoryId, out var spent)) continue;
            var pct = spent / budget.LimitAmount * 100;

            if (pct >= 100)
            {
                await _notifications.CreateNotificationAsync(userId, "budget_exceeded",
                    $"Бюджет «{budget.Category.Name}» превышен! Потрачено ₽{spent:N0} из ₽{budget.LimitAmount:N0}",
                    budget.Id);
            }
            else if (pct >= 80)
            {
                await _notifications.CreateNotificationAsync(userId, "budget_warning",
                    $"Бюджет «{budget.Category.Name}» достиг {pct:N0}%. Остаток ₽{budget.LimitAmount - spent:N0} из ₽{budget.LimitAmount:N0}",
                    budget.Id);
            }
        }
    }
}
