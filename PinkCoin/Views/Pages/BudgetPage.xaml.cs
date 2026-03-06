using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Microsoft.Extensions.DependencyInjection;
using PinkCoin.Services.Interfaces;
using PinkCoin.Views.Dialogs;

namespace PinkCoin.Views.Pages;

public partial class BudgetPage : Page
{
    private int _month;
    private int _year;

    private static readonly string[] MonthNames =
        { "", "Январь", "Февраль", "Март", "Апрель", "Май", "Июнь",
          "Июль", "Август", "Сентябрь", "Октябрь", "Ноябрь", "Декабрь" };

    public BudgetPage()
    {
        InitializeComponent();
        var now = DateTime.Now;
        _month = now.Month;
        _year = now.Year;
        Loaded += async (_, _) => await LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        if (App.CurrentUser == null) return;
        var userId = App.CurrentUser.Id;

        MonthText.Text = $"{MonthNames[_month]} {_year}";

        using var scope = App.Services.CreateScope();
        var budgetService = scope.ServiceProvider.GetRequiredService<IBudgetService>();
        var categoryService = scope.ServiceProvider.GetRequiredService<ICategoryService>();

        var budgets = await budgetService.GetBudgetsAsync(userId, _month, _year);
        var spending = await budgetService.GetBudgetSpendingAsync(userId, _month, _year);
        var categories = await categoryService.GetCategoriesAsync(userId, "expense");
        var catMap = categories.ToDictionary(c => c.Id, c => c);

        var maxBarWidth = 1200.0;

        var items = budgets.Select(b =>
        {
            var spent = spending.ContainsKey(b.CategoryId) ? spending[b.CategoryId] : 0;
            var pct = b.LimitAmount > 0 ? (int)(spent / b.LimitAmount * 100) : 0;

            Brush barColor;
            Brush pctColor;
            if (pct >= 100)
            {
                barColor = new SolidColorBrush(Color.FromRgb(229, 115, 115));
                pctColor = barColor;
            }
            else if (pct >= 80)
            {
                barColor = new SolidColorBrush(Color.FromRgb(245, 166, 35));
                pctColor = barColor;
            }
            else
            {
                barColor = new SolidColorBrush(Color.FromRgb(76, 175, 80));
                pctColor = barColor;
            }

            var cat = catMap.ContainsKey(b.CategoryId) ? catMap[b.CategoryId] : null;
            var dotColorStr = cat?.Color ?? "#FFDCE8";

            return new BudgetPageItem
            {
                Id = b.Id,
                Name = cat?.Name ?? "Категория",
                StatsStr = $"{Services.LocalizationManager.CurrencySymbol} {spent:N0} / {Services.LocalizationManager.CurrencySymbol} {b.LimitAmount:N0}",
                PctStr = $"{pct}%",
                PctColor = pctColor,
                DotColor = new SolidColorBrush((Color)ColorConverter.ConvertFromString(dotColorStr)!),
                BarColor = barColor,
                BarWidth = Math.Min(maxBarWidth, maxBarWidth * Math.Min(pct, 100) / 100.0)
            };
        }).ToList();

        BudgetList.ItemsSource = items;
    }

    private void PrevMonth_Click(object sender, MouseButtonEventArgs e)
    {
        _month--;
        if (_month < 1) { _month = 12; _year--; }
        _ = LoadDataAsync();
    }

    private void NextMonth_Click(object sender, MouseButtonEventArgs e)
    {
        _month++;
        if (_month > 12) { _month = 1; _year++; }
        _ = LoadDataAsync();
    }

    private async void AddBudget_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new SetBudgetDialog(_month, _year) { Owner = Window.GetWindow(this) };
        if (dialog.ShowDialog() == true)
            await LoadDataAsync();
    }
}

public class BudgetPageItem
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string StatsStr { get; set; } = "";
    public string PctStr { get; set; } = "";
    public Brush PctColor { get; set; } = Brushes.Green;
    public Brush DotColor { get; set; } = Brushes.Pink;
    public Brush BarColor { get; set; } = Brushes.Green;
    public double BarWidth { get; set; }
}
