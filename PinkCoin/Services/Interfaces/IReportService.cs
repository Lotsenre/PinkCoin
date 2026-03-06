namespace PinkCoin.Services.Interfaces;

public interface IReportService
{
    Task<List<MonthlyReport>> GetMonthlyReportAsync(int userId, int year);
    Task<Dictionary<string, decimal>> GetCategoryBreakdownAsync(int userId, DateOnly from, DateOnly to);
    Task<byte[]> ExportToCsvAsync(int userId, DateOnly from, DateOnly to);
}

public class MonthlyReport
{
    public int Month { get; set; }
    public int Year { get; set; }
    public decimal Income { get; set; }
    public decimal Expense { get; set; }
    public decimal Balance => Income - Expense;
}
