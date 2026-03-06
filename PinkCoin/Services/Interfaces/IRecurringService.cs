using PinkCoin.Models;

namespace PinkCoin.Services.Interfaces;

public interface IRecurringService
{
    Task<List<RecurringTransaction>> GetRecurringAsync(int userId);
    Task<RecurringTransaction> CreateRecurringAsync(RecurringTransaction recurring);
    Task<RecurringTransaction> UpdateRecurringAsync(RecurringTransaction recurring);
    Task DeleteRecurringAsync(int recurringId);
    Task ToggleActiveAsync(int recurringId);
    Task ProcessDueRecurringAsync(int userId);
}
