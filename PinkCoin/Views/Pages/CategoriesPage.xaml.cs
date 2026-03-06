using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.Extensions.DependencyInjection;
using PinkCoin.Models;
using PinkCoin.Services.Interfaces;
using PinkCoin.Views.Dialogs;

namespace PinkCoin.Views.Pages;

public partial class CategoriesPage : Page
{
    public CategoriesPage()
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
        var categoryService = scope.ServiceProvider.GetRequiredService<ICategoryService>();

        var expenseCategories = await categoryService.GetCategoriesAsync(userId, "expense");
        var incomeCategories = await categoryService.GetCategoriesAsync(userId, "income");
        var expenseTotals = await categoryService.GetCategoryTotalsAsync(userId, month, year, "expense");
        var incomeTotals = await categoryService.GetCategoryTotalsAsync(userId, month, year, "income");

        var monthNames = new[] { "", "январь", "февраль", "март", "апрель", "май", "июнь",
            "июль", "август", "сентябрь", "октябрь", "ноябрь", "декабрь" };

        var totalExpense = expenseTotals.Values.Sum();
        var totalIncome = incomeTotals.Values.Sum();

        var cs = Services.LocalizationManager.CurrencySymbol;
        ExpenseSumText.Text = $"{cs} {totalExpense:N2} / {monthNames[month]}";
        IncomeSumText.Text = $"{cs} {totalIncome:N2} / {monthNames[month]}";

        var expenseItems = expenseCategories.Select((c, idx) => new CategoryDisplayItem
        {
            Id = c.Id,
            Name = c.Name,
            Icon = c.Icon ?? "📦",
            IconBg = new SolidColorBrush((Color)ColorConverter.ConvertFromString(c.Color ?? "#FFDCE8")!),
            TotalStr = expenseTotals.ContainsKey(c.Id) ? $"{cs} {expenseTotals[c.Id]:N0}" : $"{cs} 0",
            RowBg = idx % 2 == 1
                ? new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFF8FB")!)
                : Brushes.Transparent
        }).ToList();

        var incomeItems = incomeCategories.Select((c, idx) => new CategoryDisplayItem
        {
            Id = c.Id,
            Name = c.Name,
            Icon = c.Icon ?? "💵",
            IconBg = new SolidColorBrush((Color)ColorConverter.ConvertFromString(c.Color ?? "#E8F5E9")!),
            TotalStr = incomeTotals.ContainsKey(c.Id) ? $"{cs} {incomeTotals[c.Id]:N0}" : $"{cs} 0",
            RowBg = idx % 2 == 1
                ? new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F9FBF9")!)
                : Brushes.Transparent
        }).ToList();

        ExpenseList.ItemsSource = expenseItems;
        IncomeList.ItemsSource = incomeItems;
    }

    private async void AddCategory_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new AddCategoryDialog { Owner = Window.GetWindow(this) };
        if (dialog.ShowDialog() == true)
            await LoadDataAsync();
    }
}

public class CategoryDisplayItem
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Icon { get; set; } = "📦";
    public Brush IconBg { get; set; } = Brushes.Pink;
    public string TotalStr { get; set; } = "";
    public Brush RowBg { get; set; } = Brushes.Transparent;
}
