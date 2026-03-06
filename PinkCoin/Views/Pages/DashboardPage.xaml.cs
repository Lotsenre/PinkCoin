using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using Microsoft.Extensions.DependencyInjection;
using PinkCoin.Models;
using PinkCoin.Services.Interfaces;
using SkiaSharp;

namespace PinkCoin.Views.Pages;

public partial class DashboardPage : Page
{
    public DashboardPage()
    {
        InitializeComponent();
        Loaded += async (_, _) => await LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        if (App.CurrentUser == null) return;
        var userId = App.CurrentUser.Id;
        var now = DateTime.Now;
        var month = now.Month;
        var year = now.Year;

        using var scope = App.Services.CreateScope();
        var accountService = scope.ServiceProvider.GetRequiredService<IAccountService>();
        var txService = scope.ServiceProvider.GetRequiredService<ITransactionService>();
        var budgetService = scope.ServiceProvider.GetRequiredService<IBudgetService>();
        var categoryService = scope.ServiceProvider.GetRequiredService<ICategoryService>();

        // Stats
        var totalBalance = await accountService.GetTotalBalanceAsync(userId);
        var income = await txService.GetTotalIncomeAsync(userId, month, year);
        var expense = await txService.GetTotalExpenseAsync(userId, month, year);
        var savings = income - expense;

        var cs = Services.LocalizationManager.CurrencySymbol;
        TotalBalanceText.Text = $"{cs} {totalBalance:N2}";
        IncomeText.Text = $"{cs} {income:N2}";
        ExpenseText.Text = $"{cs} {expense:N2}";
        SavingsText.Text = $"{cs} {savings:N2}";

        // Recent transactions
        var recent = await txService.GetRecentTransactionsAsync(userId, 5);
        var txItems = recent.Select(t => new TxDisplayItem
        {
            Icon = t.Type == "income" ? "💵" : "🛒",
            Title = t.Category?.Name != null
                ? (t.Description != null ? $"{t.Category.Name} — {t.Description}" : t.Category.Name)
                : (t.Description ?? "Операция"),
            DateStr = t.TransactionDate.ToString("dd MMM yyyy", new CultureInfo("ru-RU")),
            AmountStr = t.Type == "income" ? $"+ {cs} {t.Amount:N0}" : $"- {cs} {t.Amount:N0}",
            AmountColor = t.Type == "income" ? new SolidColorBrush(Color.FromRgb(76, 175, 80)) : new SolidColorBrush(Color.FromRgb(229, 115, 115))
        }).ToList();
        RecentTxList.ItemsSource = txItems;

        // Pie chart
        var monthNames = new[] { "", "Январь", "Февраль", "Март", "Апрель", "Май", "Июнь",
            "Июль", "Август", "Сентябрь", "Октябрь", "Ноябрь", "Декабрь" };
        PieSubTitle.Text = $"{monthNames[month]} {year}";

        var categoryTotals = await categoryService.GetCategoryTotalsAsync(userId, month, year, "expense");
        var categories = await categoryService.GetCategoriesAsync(userId, "expense");
        var catMap = categories.ToDictionary(c => c.Id, c => c);

        var pieColors = new SKColor[]
        {
            SKColor.Parse("#E882B4"), SKColor.Parse("#FFB3C6"), SKColor.Parse("#FFA0A0"),
            SKColor.Parse("#C9A0C0"), SKColor.Parse("#FFDCE8"), SKColor.Parse("#C06090")
        };

        var pieSeries = new List<ISeries>();
        var legendItems = new List<LegendItem>();
        var totalExp = categoryTotals.Values.Sum();
        int i = 0;

        foreach (var kvp in categoryTotals.OrderByDescending(x => x.Value))
        {
            var catName = catMap.ContainsKey(kvp.Key) ? catMap[kvp.Key].Name : "Прочее";
            var color = pieColors[i % pieColors.Length];
            var pct = totalExp > 0 ? (int)(kvp.Value / totalExp * 100) : 0;

            pieSeries.Add(new PieSeries<decimal>
            {
                Values = new[] { kvp.Value },
                Name = catName,
                Fill = new SolidColorPaint(color),
                MaxRadialColumnWidth = 60
            });
            legendItems.Add(new LegendItem
            {
                Name = catName,
                Percent = $"{pct}%",
                Color = new SolidColorBrush(Color.FromRgb(color.Red, color.Green, color.Blue))
            });
            i++;
        }
        var pieChart = new LiveChartsCore.SkiaSharpView.WPF.PieChart
        {
            Series = pieSeries,
            Width = 200,
            Height = 200
        };
        PieChartHost.Content = pieChart;
        LegendList.ItemsSource = legendItems;

        // Budget alerts
        BudgetTitle.Text = $"Бюджеты на {monthNames[month].ToLower()}";
        var budgets = await budgetService.GetBudgetsAsync(userId, month, year);
        var spending = await budgetService.GetBudgetSpendingAsync(userId, month, year);
        var maxBarWidth = 360.0;

        var budgetItems = budgets.Select(b =>
        {
            var spent = spending.ContainsKey(b.CategoryId) ? spending[b.CategoryId] : 0;
            var pct = b.LimitAmount > 0 ? (int)(spent / b.LimitAmount * 100) : 0;
            string? warning = null;
            Brush? warningColor = null;
            Brush barColor;

            if (pct >= 100)
            {
                barColor = new SolidColorBrush(Color.FromRgb(229, 115, 115));
                warning = "🚨 Лимит превышен!";
                warningColor = barColor;
            }
            else if (pct >= 80)
            {
                barColor = new SolidColorBrush(Color.FromRgb(245, 166, 35));
                warning = "⚠ Приближается к лимиту!";
                warningColor = barColor;
            }
            else
            {
                barColor = new SolidColorBrush(Color.FromRgb(76, 175, 80));
            }

            return new BudgetDisplayItem
            {
                Name = b.Category?.Name ?? "Категория",
                PctText = $"{pct}% от {cs}{b.LimitAmount:N0}",
                BarWidth = Math.Min(maxBarWidth, maxBarWidth * Math.Min(pct, 100) / 100.0),
                BarColor = barColor,
                Warning = warning,
                WarningColor = warningColor
            };
        }).ToList();

        BudgetList.ItemsSource = budgetItems;
    }

    private void AllTransactions_Click(object sender, MouseButtonEventArgs e)
    {
        if (Window.GetWindow(this) is MainWindow mw)
            mw.NavigateToPage("Transactions");
    }

    private void AllBudgets_Click(object sender, MouseButtonEventArgs e)
    {
        if (Window.GetWindow(this) is MainWindow mw)
            mw.NavigateToPage("Budget");
    }
}

// Display models for Dashboard
public class TxDisplayItem
{
    public string Icon { get; set; } = "";
    public string Title { get; set; } = "";
    public string DateStr { get; set; } = "";
    public string AmountStr { get; set; } = "";
    public Brush AmountColor { get; set; } = Brushes.Black;
}

public class LegendItem
{
    public string Name { get; set; } = "";
    public string Percent { get; set; } = "";
    public Brush Color { get; set; } = Brushes.Pink;
}

public class BudgetDisplayItem
{
    public string Name { get; set; } = "";
    public string PctText { get; set; } = "";
    public double BarWidth { get; set; }
    public Brush BarColor { get; set; } = Brushes.Green;
    public string? Warning { get; set; }
    public Brush? WarningColor { get; set; }
}
