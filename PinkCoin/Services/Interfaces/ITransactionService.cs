using PinkCoin.Models;

namespace PinkCoin.Services.Interfaces;

public interface ITransactionService
{
    Task<List<Transaction>> GetTransactionsAsync(int userId, DateOnly? from = null, DateOnly? to = null,
        string? type = null, int? categoryId = null, int? accountId = null, string? search = null,
        int page = 1, int pageSize = 20);
    Task<int> GetTransactionCountAsync(int userId, DateOnly? from = null, DateOnly? to = null,
        string? type = null, int? categoryId = null, int? accountId = null, string? search = null);
    Task<Transaction> CreateTransactionAsync(Transaction transaction);
    Task<Transaction> UpdateTransactionAsync(Transaction transaction);
    Task DeleteTransactionAsync(int transactionId);
    Task<decimal> GetTotalIncomeAsync(int userId, int month, int year);
    Task<decimal> GetTotalExpenseAsync(int userId, int month, int year);
    Task<List<Transaction>> GetRecentTransactionsAsync(int userId, int count = 5);
}
