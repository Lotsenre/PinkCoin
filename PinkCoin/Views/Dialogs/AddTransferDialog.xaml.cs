using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using PinkCoin.Models;
using PinkCoin.Services.Interfaces;

namespace PinkCoin.Views.Dialogs;

public partial class AddTransferDialog : Window
{
    private List<Account> _accounts = new();

    public AddTransferDialog()
    {
        InitializeComponent();
        DatePick.SelectedDate = DateTime.Today;
        Loaded += async (_, _) => await LoadAccountsAsync();
    }

    private async Task LoadAccountsAsync()
    {
        if (App.CurrentUser == null) return;

        using var scope = App.Services.CreateScope();
        var accountService = scope.ServiceProvider.GetRequiredService<IAccountService>();
        _accounts = await accountService.GetAccountsAsync(App.CurrentUser.Id);

        FromCombo.ItemsSource = _accounts.ToList();
        ToCombo.ItemsSource = _accounts.ToList();

        if (_accounts.Count > 0) FromCombo.SelectedIndex = 0;
        if (_accounts.Count > 1) ToCombo.SelectedIndex = 1;
    }

    private async void Save_Click(object sender, RoutedEventArgs e)
    {
        if (FromCombo.SelectedItem is not Account fromAcc)
        {
            MessageBox.Show("Выберите счёт-источник", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (ToCombo.SelectedItem is not Account toAcc)
        {
            MessageBox.Show("Выберите счёт-назначение", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (fromAcc.Id == toAcc.Id)
        {
            MessageBox.Show("Нельзя переводить на тот же счёт", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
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
        var transferService = scope.ServiceProvider.GetRequiredService<ITransferService>();

        await transferService.CreateTransferAsync(new Transfer
        {
            UserId = App.CurrentUser!.Id,
            FromAccountId = fromAcc.Id,
            ToAccountId = toAcc.Id,
            Amount = amount,
            Description = string.IsNullOrWhiteSpace(DescriptionBox.Text) ? null : DescriptionBox.Text.Trim(),
            TransferDate = DateOnly.FromDateTime(DatePick.SelectedDate.Value)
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
