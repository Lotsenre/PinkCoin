using System.Windows;
using System.Windows.Controls;
using Microsoft.Extensions.DependencyInjection;
using PinkCoin.Models;
using PinkCoin.Services.Interfaces;

namespace PinkCoin.Views.Dialogs;

public partial class AddAccountDialog : Window
{
    public AddAccountDialog()
    {
        InitializeComponent();
    }

    private async void Create_Click(object sender, RoutedEventArgs e)
    {
        var name = NameBox.Text.Trim();
        if (string.IsNullOrEmpty(name))
        {
            MessageBox.Show("Введите название счёта", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (!decimal.TryParse(BalanceBox.Text.Trim().Replace(',', '.'),
            System.Globalization.NumberStyles.Any,
            System.Globalization.CultureInfo.InvariantCulture, out var balance))
        {
            MessageBox.Show("Некорректная сумма", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var type = (TypeCombo.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "card";
        var currency = (CurrencyCombo.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "RUB";

        using var scope = App.Services.CreateScope();
        var accountService = scope.ServiceProvider.GetRequiredService<IAccountService>();

        await accountService.CreateAccountAsync(new Account
        {
            UserId = App.CurrentUser!.Id,
            Name = name,
            Type = type,
            Currency = currency,
            Balance = balance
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
