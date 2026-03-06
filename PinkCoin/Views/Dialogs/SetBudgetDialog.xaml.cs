using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using PinkCoin.Models;
using PinkCoin.Services.Interfaces;

namespace PinkCoin.Views.Dialogs;

public partial class SetBudgetDialog : Window
{
    private readonly int _month;
    private readonly int _year;

    public SetBudgetDialog(int month, int year)
    {
        InitializeComponent();
        _month = month;
        _year = year;

        var monthNames = new[] { "", "январь", "февраль", "март", "апрель", "май", "июнь",
            "июль", "август", "сентябрь", "октябрь", "ноябрь", "декабрь" };
        DialogTitle.Text = $"Лимит на {monthNames[month]} {year}";

        Loaded += async (_, _) => await LoadCategoriesAsync();
    }

    private async Task LoadCategoriesAsync()
    {
        if (App.CurrentUser == null) return;

        using var scope = App.Services.CreateScope();
        var categoryService = scope.ServiceProvider.GetRequiredService<ICategoryService>();
        var categories = await categoryService.GetCategoriesAsync(App.CurrentUser.Id, "expense");
        CategoryCombo.ItemsSource = categories;
        if (categories.Count > 0) CategoryCombo.SelectedIndex = 0;
    }

    private async void Save_Click(object sender, RoutedEventArgs e)
    {
        if (CategoryCombo.SelectedItem is not Category category)
        {
            MessageBox.Show("Выберите категорию", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (!decimal.TryParse(LimitBox.Text.Trim().Replace(',', '.'),
            System.Globalization.NumberStyles.Any,
            System.Globalization.CultureInfo.InvariantCulture, out var limit) || limit <= 0)
        {
            MessageBox.Show("Введите корректный лимит", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        using var scope = App.Services.CreateScope();
        var budgetService = scope.ServiceProvider.GetRequiredService<IBudgetService>();

        await budgetService.SetBudgetAsync(new Budget
        {
            UserId = App.CurrentUser!.Id,
            CategoryId = category.Id,
            LimitAmount = limit,
            Month = (short)_month,
            Year = (short)_year
        });

        DialogResult = true;
        Close();
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
