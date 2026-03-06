using System.Windows;
using System.Windows.Controls;
using Microsoft.Extensions.DependencyInjection;
using PinkCoin.Models;
using PinkCoin.Services.Interfaces;

namespace PinkCoin.Views.Dialogs;

public partial class AddRecurringDialog : Window
{
    private List<Account> _accounts = new();
    private List<Category> _categories = new();

    public AddRecurringDialog()
    {
        InitializeComponent();
        DatePick.SelectedDate = DateTime.Today.AddMonths(1);
        Loaded += async (_, _) => await LoadComboDataAsync();
    }

    private async Task LoadComboDataAsync()
    {
        if (App.CurrentUser == null) return;
        var userId = App.CurrentUser.Id;

        using var scope = App.Services.CreateScope();
        var accountService = scope.ServiceProvider.GetRequiredService<IAccountService>();
        var categoryService = scope.ServiceProvider.GetRequiredService<ICategoryService>();

        _accounts = await accountService.GetAccountsAsync(userId);
        AccountCombo.ItemsSource = _accounts;
        if (_accounts.Count > 0) AccountCombo.SelectedIndex = 0;

        var type = GetSelectedType();
        _categories = await categoryService.GetCategoriesAsync(userId, type);
        CategoryCombo.ItemsSource = _categories;
        if (_categories.Count > 0) CategoryCombo.SelectedIndex = 0;
    }

    private string GetSelectedType()
        => (TypeCombo.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "expense";

    private async void TypeCombo_Changed(object sender, SelectionChangedEventArgs e)
    {
        if (App.CurrentUser == null || !IsLoaded) return;

        using var scope = App.Services.CreateScope();
        var categoryService = scope.ServiceProvider.GetRequiredService<ICategoryService>();
        _categories = await categoryService.GetCategoriesAsync(App.CurrentUser.Id, GetSelectedType());
        CategoryCombo.ItemsSource = _categories;
        if (_categories.Count > 0) CategoryCombo.SelectedIndex = 0;
    }

    private async void Save_Click(object sender, RoutedEventArgs e)
    {
        if (AccountCombo.SelectedItem is not Account account)
        {
            MessageBox.Show("Выберите счёт", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (CategoryCombo.SelectedItem is not Category category)
        {
            MessageBox.Show("Выберите категорию", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (!decimal.TryParse(AmountBox.Text.Trim().Replace(',', '.'),
            System.Globalization.NumberStyles.Any,
            System.Globalization.CultureInfo.InvariantCulture, out var amount) || amount <= 0)
        {
            MessageBox.Show("Введите корректную сумму", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (DatePick.SelectedDate == null)
        {
            MessageBox.Show("Выберите дату", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var frequency = (FrequencyCombo.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "monthly";

        using var scope = App.Services.CreateScope();
        var recurringService = scope.ServiceProvider.GetRequiredService<IRecurringService>();

        await recurringService.CreateRecurringAsync(new RecurringTransaction
        {
            UserId = App.CurrentUser!.Id,
            AccountId = account.Id,
            CategoryId = category.Id,
            Type = GetSelectedType(),
            Amount = amount,
            Description = string.IsNullOrWhiteSpace(DescriptionBox.Text) ? null : DescriptionBox.Text.Trim(),
            Frequency = frequency,
            NextDate = DateOnly.FromDateTime(DatePick.SelectedDate.Value)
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
