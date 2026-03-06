using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.Extensions.DependencyInjection;
using PinkCoin.Services.Interfaces;
using PinkCoin.Views.Dialogs;

namespace PinkCoin.Views.Pages;

public partial class RecurringPage : Page
{
    public RecurringPage()
    {
        InitializeComponent();
        Loaded += async (_, _) => await LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        if (App.CurrentUser == null) return;

        using var scope = App.Services.CreateScope();
        var recurringService = scope.ServiceProvider.GetRequiredService<IRecurringService>();
        var items = await recurringService.GetRecurringAsync(App.CurrentUser.Id);

        var displayItems = items.Select((r, idx) => new RecurringDisplayItem
        {
            Id = r.Id,
            Description = r.Description ?? "—",
            TypeStr = r.Type == "income" ? "Доход" : "Расход",
            TypeColor = r.Type == "income"
                ? new SolidColorBrush(Color.FromRgb(76, 175, 80))
                : new SolidColorBrush(Color.FromRgb(229, 115, 115)),
            AmountStr = r.Type == "income"
                ? $"+ {r.Amount:N0} {Services.LocalizationManager.CurrencySymbol}"
                : $"- {r.Amount:N0} {Services.LocalizationManager.CurrencySymbol}",
            AccountName = r.Account?.Name ?? "—",
            FrequencyStr = r.Frequency switch
            {
                "weekly" => "Еженедельно",
                "monthly" => "Ежемесячно",
                "yearly" => "Ежегодно",
                _ => r.Frequency
            },
            NextDateStr = r.NextDate.ToString("dd.MM.yyyy"),
            RowBg = idx % 2 == 1
                ? new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFF8FB")!)
                : Brushes.Transparent
        }).ToList();

        RecurringList.ItemsSource = displayItems;
    }

    private async void AddRecurring_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new AddRecurringDialog { Owner = Window.GetWindow(this) };
        if (dialog.ShowDialog() == true)
            await LoadDataAsync();
    }

    private async void DeleteRecurring_Click(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (sender is System.Windows.Controls.TextBlock tb && tb.Tag is int recurringId)
        {
            var result = MessageBox.Show("Удалить этот шаблон?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result != MessageBoxResult.Yes) return;

            using var scope = App.Services.CreateScope();
            var recurringService = scope.ServiceProvider.GetRequiredService<IRecurringService>();
            await recurringService.DeleteRecurringAsync(recurringId);
            await LoadDataAsync();
        }
    }
}

public class RecurringDisplayItem
{
    public int Id { get; set; }
    public string Description { get; set; } = "";
    public string TypeStr { get; set; } = "";
    public Brush TypeColor { get; set; } = Brushes.Red;
    public string AmountStr { get; set; } = "";
    public string AccountName { get; set; } = "";
    public string FrequencyStr { get; set; } = "";
    public string NextDateStr { get; set; } = "";
    public Brush RowBg { get; set; } = Brushes.Transparent;
}
