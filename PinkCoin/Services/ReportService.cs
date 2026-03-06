using System.Globalization;
using System.IO;
using System.Text;
using CsvHelper;
using Microsoft.EntityFrameworkCore;
using PinkCoin.Data;
using PinkCoin.Services.Interfaces;

namespace PinkCoin.Services;

public class ReportService : IReportService
{
    private readonly AppDbContext _db;

    public ReportService(AppDbContext db) => _db = db;

    public async Task<List<MonthlyReport>> GetMonthlyReportAsync(int userId, int year)
    {
        var transactions = await _db.Transactions
            .Include(t => t.Account)
            .Where(t => t.Account.UserId == userId && t.TransactionDate.Year == year)
            .ToListAsync();

        return Enumerable.Range(1, 12).Select(month => new MonthlyReport
        {
            Month = month,
            Year = year,
            Income = transactions.Where(t => t.Type == "income" && t.TransactionDate.Month == month).Sum(t => t.Amount),
            Expense = transactions.Where(t => t.Type == "expense" && t.TransactionDate.Month == month).Sum(t => t.Amount)
        }).ToList();
    }

    public async Task<Dictionary<string, decimal>> GetCategoryBreakdownAsync(int userId, DateOnly from, DateOnly to)
        => await _db.Transactions
            .Include(t => t.Account)
            .Include(t => t.Category)
            .Where(t => t.Account.UserId == userId && t.Type == "expense"
                && t.TransactionDate >= from && t.TransactionDate <= to)
            .GroupBy(t => t.Category.Name)
            .ToDictionaryAsync(g => g.Key, g => g.Sum(t => t.Amount));

    public async Task<byte[]> ExportToCsvAsync(int userId, DateOnly from, DateOnly to)
    {
        var transactions = await _db.Transactions
            .Include(t => t.Account)
            .Include(t => t.Category)
            .Where(t => t.Account.UserId == userId
                && t.TransactionDate >= from && t.TransactionDate <= to)
            .OrderByDescending(t => t.TransactionDate)
            .ToListAsync();

        using var ms = new MemoryStream();
        using var writer = new StreamWriter(ms, Encoding.UTF8);
        using var csv = new CsvWriter(writer, CultureInfo.InvariantCulture);

        csv.WriteField("Дата");
        csv.WriteField("Тип");
        csv.WriteField("Категория");
        csv.WriteField("Счёт");
        csv.WriteField("Сумма");
        csv.WriteField("Описание");
        await csv.NextRecordAsync();

        foreach (var t in transactions)
        {
            csv.WriteField(t.TransactionDate.ToString("dd.MM.yyyy"));
            csv.WriteField(t.Type == "income" ? "Доход" : "Расход");
            csv.WriteField(t.Category.Name);
            csv.WriteField(t.Account.Name);
            csv.WriteField(t.Amount);
            csv.WriteField(t.Description ?? "");
            await csv.NextRecordAsync();
        }

        await writer.FlushAsync();
        return ms.ToArray();
    }
}
