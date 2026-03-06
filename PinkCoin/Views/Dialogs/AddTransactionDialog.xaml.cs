using System.Windows;
using System.Windows.Controls;
using Microsoft.Extensions.DependencyInjection;
using PinkCoin.Models;
using PinkCoin.Services.Interfaces;

namespace PinkCoin.Views.Dialogs;

public partial class AddTransactionDialog : Window
{
    private readonly Transaction? _existing;
    private List<Account> _accounts = new();
    private List<Category> _categories = new();

    public AddTransactionDialog(Transaction? existing = null)
    {
        InitializeComponent();
        _existing = existing;
        DatePick.SelectedDate = DateTime.Today;

        if (_existing != null)
        {
            DialogTitle.Text = "Редактировать операцию";
            SaveBtn.Content = "Сохранить";
        }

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

        var type = GetSelectedType();
        _categories = await categoryService.GetCategoriesAsync(userId, type);
        CategoryCombo.ItemsSource = _categories;

        if (_existing != null)
        {
            TypeCombo.SelectedIndex = _existing.Type == "income" ? 1 : 0;
            AccountCombo.SelectedItem = _accounts.FirstOrDefault(a => a.Id == _existing.AccountId);
            CategoryCombo.SelectedItem = _categories.FirstOrDefault(c => c.Id == _existing.CategoryId);
            AmountBox.Text = _existing.Amount.ToString("F2");
            DescriptionBox.Text = _existing.Description ?? "";
            DatePick.SelectedDate = _existing.TransactionDate.ToDateTime(TimeOnly.MinValue);
        }
        else if (_accounts.Count > 0)
        {
            AccountCombo.SelectedIndex = 0;
        }

        if (_categories.Count > 0 && CategoryCombo.SelectedItem == null)
            CategoryCombo.SelectedIndex = 0;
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

        using var scope = App.Services.CreateScope();
        var txService = scope.ServiceProvider.GetRequiredService<ITransactionService>();

        if (_existing != null)
        {
            _existing.Type = GetSelectedType();
            _existing.AccountId = account.Id;
            _existing.CategoryId = category.Id;
            _existing.Amount = amount;
            _existing.Description = string.IsNullOrWhiteSpace(DescriptionBox.Text) ? null : DescriptionBox.Text.Trim();
            _existing.TransactionDate = DateOnly.FromDateTime(DatePick.SelectedDate.Value);
            await txService.UpdateTransactionAsync(_existing);
        }
        else
        {
            await txService.CreateTransactionAsync(new Transaction
            {
                AccountId = account.Id,
                CategoryId = category.Id,
                Type = GetSelectedType(),
                Amount = amount,
                Description = string.IsNullOrWhiteSpace(DescriptionBox.Text) ? null : DescriptionBox.Text.Trim(),
                TransactionDate = DateOnly.FromDateTime(DatePick.SelectedDate.Value)
            });
        }

        DialogResult = true;
        Close();
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
