using PinkCoin.Models;

namespace PinkCoin.Services.Interfaces;

public interface IBudgetService
{
    Task<List<Budget>> GetBudgetsAsync(int userId, int month, int year);
    Task<Budget> SetBudgetAsync(Budget budget);
    Task DeleteBudgetAsync(int budgetId);
    Task CopyBudgetsFromPreviousMonthAsync(int userId, int month, int year);
    Task<Dictionary<int, decimal>> GetBudgetSpendingAsync(int userId, int month, int year);
    Task CheckBudgetWarningsAsync(int userId, int month, int year);
}
