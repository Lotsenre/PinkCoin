using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Microsoft.Extensions.DependencyInjection;
using PinkCoin.Services.Interfaces;
using PinkCoin.Views.Dialogs;

namespace PinkCoin.Views.Pages;

public partial class TransfersPage : Page
{
    public TransfersPage()
    {
        InitializeComponent();
        Loaded += async (_, _) => await LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        if (App.CurrentUser == null) return;

        using var scope = App.Services.CreateScope();
        var transferService = scope.ServiceProvider.GetRequiredService<ITransferService>();
        var transfers = await transferService.GetTransfersAsync(App.CurrentUser.Id);

        var items = transfers.Select((t, idx) => new TransferDisplayItem
        {
            Id = t.Id,
            DateStr = t.TransferDate.ToString("dd.MM.yy"),
            FromName = t.FromAccount?.Name ?? "—",
            ToName = t.ToAccount?.Name ?? "—",
            AmountStr = $"{t.Amount:N0} {Services.LocalizationManager.CurrencySymbol}",
            Description = t.Description ?? "—",
            RowBg = idx % 2 == 1
                ? new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFF8FB")!)
                : Brushes.Transparent
        }).ToList();

        TransferList.ItemsSource = items;
    }

    private async void AddTransfer_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new AddTransferDialog { Owner = Window.GetWindow(this) };
        if (dialog.ShowDialog() == true)
            await LoadDataAsync();
    }

    private async void Delete_Click(object sender, MouseButtonEventArgs e)
    {
        if (sender is TextBlock tb && tb.Tag is int id)
        {
            var result = MessageBox.Show("Удалить этот перевод?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result != MessageBoxResult.Yes) return;

            using var scope = App.Services.CreateScope();
            var transferService = scope.ServiceProvider.GetRequiredService<ITransferService>();
            await transferService.DeleteTransferAsync(id);
            await LoadDataAsync();
        }
    }
}

public class TransferDisplayItem
{
    public int Id { get; set; }
    public string DateStr { get; set; } = "";
    public string FromName { get; set; } = "";
    public string ToName { get; set; } = "";
    public string AmountStr { get; set; } = "";
    public string Description { get; set; } = "";
    public Brush RowBg { get; set; } = Brushes.Transparent;
}
