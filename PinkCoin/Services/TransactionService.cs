using Microsoft.EntityFrameworkCore;
using PinkCoin.Data;
using PinkCoin.Models;
using PinkCoin.Services.Interfaces;

namespace PinkCoin.Services;

public class TransactionService : ITransactionService
{
    private readonly AppDbContext _db;

    public TransactionService(AppDbContext db) => _db = db;

    private IQueryable<Transaction> BuildQuery(int userId, DateOnly? from, DateOnly? to,
        string? type, int? categoryId, int? accountId, string? search)
    {
        var query = _db.Transactions
            .Include(t => t.Account)
            .Include(t => t.Category)
            .Where(t => t.Account.UserId == userId);

        if (from.HasValue) query = query.Where(t => t.TransactionDate >= from.Value);
        if (to.HasValue) query = query.Where(t => t.TransactionDate <= to.Value);
        if (!string.IsNullOrEmpty(type)) query = query.Where(t => t.Type == type);
        if (categoryId.HasValue) query = query.Where(t => t.CategoryId == categoryId.Value);
        if (accountId.HasValue) query = query.Where(t => t.AccountId == accountId.Value);
        if (!string.IsNullOrEmpty(search))
            query = query.Where(t => t.Description != null && t.Description.Contains(search));

        return query;
    }

    public async Task<List<Transaction>> GetTransactionsAsync(int userId, DateOnly? from, DateOnly? to,
        string? type, int? categoryId, int? accountId, string? search, int page, int pageSize)
        => await BuildQuery(userId, from, to, type, categoryId, accountId, search)
            .OrderByDescending(t => t.TransactionDate)
            .ThenByDescending(t => t.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

    public async Task<int> GetTransactionCountAsync(int userId, DateOnly? from, DateOnly? to,
        string? type, int? categoryId, int? accountId, string? search)
        => await BuildQuery(userId, from, to, type, categoryId, accountId, search).CountAsync();

    public async Task<Transaction> CreateTransactionAsync(Transaction transaction)
    {
        transaction.CreatedAt = DateTime.UtcNow;
        transaction.UpdatedAt = DateTime.UtcNow;
        _db.Transactions.Add(transaction);
        await _db.SaveChangesAsync();

        // Update account balance
        var account = await _db.Accounts.FindAsync(transaction.AccountId);
        if (account != null)
        {
            account.Balance += transaction.Type == "income" ? transaction.Amount : -transaction.Amount;
            await _db.SaveChangesAsync();
        }

        return transaction;
    }

    public async Task<Transaction> UpdateTransactionAsync(Transaction transaction)
    {
        var old = await _db.Transactions.AsNoTracking().FirstOrDefaultAsync(t => t.Id == transaction.Id);
        if (old != null)
        {
            // Revert old balance impact
            var account = await _db.Accounts.FindAsync(old.AccountId);
            if (account != null)
            {
                account.Balance -= old.Type == "income" ? old.Amount : -old.Amount;
            }
            // Apply new balance impact
            var newAccount = await _db.Accounts.FindAsync(transaction.AccountId);
            if (newAccount != null)
            {
                newAccount.Balance += transaction.Type == "income" ? transaction.Amount : -transaction.Amount;
            }
        }

        transaction.UpdatedAt = DateTime.UtcNow;
        _db.Transactions.Update(transaction);
        await _db.SaveChangesAsync();
        return transaction;
    }

    public async Task DeleteTransactionAsync(int transactionId)
    {
        var tx = await _db.Transactions.FindAsync(transactionId);
        if (tx == null) return;

        var account = await _db.Accounts.FindAsync(tx.AccountId);
        if (account != null)
        {
            account.Balance -= tx.Type == "income" ? tx.Amount : -tx.Amount;
        }

        _db.Transactions.Remove(tx);
        await _db.SaveChangesAsync();
    }

    public async Task<decimal> GetTotalIncomeAsync(int userId, int month, int year)
        => await _db.Transactions
            .Include(t => t.Account)
            .Where(t => t.Account.UserId == userId && t.Type == "income"
                && t.TransactionDate.Month == month && t.TransactionDate.Year == year)
            .SumAsync(t => t.Amount);

    public async Task<decimal> GetTotalExpenseAsync(int userId, int month, int year)
        => await _db.Transactions
            .Include(t => t.Account)
            .Where(t => t.Account.UserId == userId && t.Type == "expense"
                && t.TransactionDate.Month == month && t.TransactionDate.Year == year)
            .SumAsync(t => t.Amount);

    public async Task<List<Transaction>> GetRecentTransactionsAsync(int userId, int count)
        => await _db.Transactions
            .Include(t => t.Account)
            .Include(t => t.Category)
            .Where(t => t.Account.UserId == userId)
            .OrderByDescending(t => t.TransactionDate)
            .ThenByDescending(t => t.CreatedAt)
            .Take(count)
            .ToListAsync();
}
