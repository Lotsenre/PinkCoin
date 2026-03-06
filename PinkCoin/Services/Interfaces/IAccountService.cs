using PinkCoin.Models;

namespace PinkCoin.Services.Interfaces;

public interface IAccountService
{
    Task<List<Account>> GetAccountsAsync(int userId);
    Task<Account> CreateAccountAsync(Account account);
    Task<Account> UpdateAccountAsync(Account account);
    Task ArchiveAccountAsync(int accountId);
    Task RecalculateBalanceAsync(int accountId);
    Task<decimal> GetTotalBalanceAsync(int userId);
    Task DeleteAccountAsync(int accountId);
}
