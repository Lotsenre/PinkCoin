using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.Extensions.DependencyInjection;
using PinkCoin.Models;
using PinkCoin.Services.Interfaces;
using PinkCoin.Views.Dialogs;

namespace PinkCoin.Views.Pages;

public partial class AccountsPage : Page
{
    public AccountsPage()
    {
        InitializeComponent();
        Loaded += async (_, _) => await LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        if (App.CurrentUser == null) return;

        using var scope = App.Services.CreateScope();
        var accountService = scope.ServiceProvider.GetRequiredService<IAccountService>();
        var accounts = await accountService.GetAccountsAsync(App.CurrentUser.Id);

        var items = accounts.Select(a => new AccountDisplayItem
        {
            Id = a.Id,
            Name = a.Name,
            Icon = GetAccountIcon(a.Type),
            IconBg = new SolidColorBrush((Color)ColorConverter.ConvertFromString(GetIconBgColor(a.Type))!),
            TypeText = a.Type,
            TypeBg = new SolidColorBrush((Color)ColorConverter.ConvertFromString(GetTypeBgColor(a.Type))!),
            TypeFg = new SolidColorBrush((Color)ColorConverter.ConvertFromString(GetTypeFgColor(a.Type))!),
            BalanceStr = $"{Services.LocalizationManager.CurrencySymbol} {a.Balance:N2}",
            StatusStr = $"{a.Currency} · {a.Type} · {(a.IsActive ? "Активен" : "Архив")}"
        }).ToList();

        AccountCards.ItemsSource = items;
    }

    private static string GetAccountIcon(string type) => type switch
    {
        "card" => "💳",
        "cash" => "💵",
        "bank" => "🏦",
        "savings" => "💰",
        _ => "💳"
    };

    private static string GetIconBgColor(string type) => type switch
    {
        "card" => "#FFDCE8",
        "cash" => "#E8F5E9",
        "bank" => "#FFF3E0",
        "savings" => "#E8F0FE",
        _ => "#FCE4EC"
    };

    private static string GetTypeBgColor(string type) => type switch
    {
        "card" => "#FFDCE8",
        "cash" => "#E8F5E9",
        "bank" => "#FFF3E0",
        "savings" => "#E8F0FE",
        _ => "#FCE4EC"
    };

    private static string GetTypeFgColor(string type) => type switch
    {
        "card" => "#C06090",
        "cash" => "#2E7D32",
        "bank" => "#E65100",
        "savings" => "#1565C0",
        _ => "#C06090"
    };

    private async void AddAccount_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new AddAccountDialog { Owner = Window.GetWindow(this) };
        if (dialog.ShowDialog() == true)
        {
            await LoadDataAsync();
        }
    }

    private async void DeleteAccount_Click(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (sender is TextBlock tb && tb.Tag is int accountId)
        {
            var result = MessageBox.Show("Удалить этот счёт?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result != MessageBoxResult.Yes) return;

            using var scope = App.Services.CreateScope();
            var accountService = scope.ServiceProvider.GetRequiredService<IAccountService>();
            await accountService.DeleteAccountAsync(accountId);
            await LoadDataAsync();
        }
    }
}

public class AccountDisplayItem
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Icon { get; set; } = "💳";
    public Brush IconBg { get; set; } = Brushes.Pink;
    public string TypeText { get; set; } = "";
    public Brush TypeBg { get; set; } = Brushes.Pink;
    public Brush TypeFg { get; set; } = Brushes.White;
    public string BalanceStr { get; set; } = "";
    public string StatusStr { get; set; } = "";
}
