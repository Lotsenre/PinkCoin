using Microsoft.EntityFrameworkCore;
using PinkCoin.Data;
using PinkCoin.Models;
using PinkCoin.Services.Interfaces;

namespace PinkCoin.Services;

public class AccountService : IAccountService
{
    private readonly AppDbContext _db;

    public AccountService(AppDbContext db) => _db = db;

    public async Task<List<Account>> GetAccountsAsync(int userId)
        => await _db.Accounts
            .Where(a => a.UserId == userId && a.IsActive)
            .OrderBy(a => a.CreatedAt)
            .ToListAsync();

    public async Task<Account> CreateAccountAsync(Account account)
    {
        account.CreatedAt = DateTime.UtcNow;
        _db.Accounts.Add(account);
        await _db.SaveChangesAsync();
        return account;
    }

    public async Task<Account> UpdateAccountAsync(Account account)
    {
        _db.Accounts.Update(account);
        await _db.SaveChangesAsync();
        return account;
    }

    public async Task ArchiveAccountAsync(int accountId)
    {
        var account = await _db.Accounts.FindAsync(accountId);
        if (account != null)
        {
            account.IsActive = false;
            await _db.SaveChangesAsync();
        }
    }

    public async Task RecalculateBalanceAsync(int accountId)
    {
        var account = await _db.Accounts
            .Include(a => a.Transactions)
            .FirstOrDefaultAsync(a => a.Id == accountId);
        if (account == null) return;

        var income = account.Transactions.Where(t => t.Type == "income").Sum(t => t.Amount);
        var expense = account.Transactions.Where(t => t.Type == "expense").Sum(t => t.Amount);

        // Also account for transfers
        var transfersOut = await _db.Transfers
            .Where(t => t.FromAccountId == accountId)
            .SumAsync(t => t.Amount);
        var transfersIn = await _db.Transfers
            .Where(t => t.ToAccountId == accountId)
            .SumAsync(t => t.Amount);

        account.Balance = income - expense - transfersOut + transfersIn;
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAccountAsync(int accountId)
    {
        var account = await _db.Accounts.FindAsync(accountId);
        if (account != null)
        {
            _db.Accounts.Remove(account);
            await _db.SaveChangesAsync();
        }
    }

    public async Task<decimal> GetTotalBalanceAsync(int userId)
        => await _db.Accounts
            .Where(a => a.UserId == userId && a.IsActive)
            .SumAsync(a => a.Balance);
}
