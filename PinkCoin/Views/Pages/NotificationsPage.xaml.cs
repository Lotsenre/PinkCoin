using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.Extensions.DependencyInjection;
using PinkCoin.Services.Interfaces;

namespace PinkCoin.Views.Pages;

public partial class NotificationsPage : Page
{
    public NotificationsPage()
    {
        InitializeComponent();
        Loaded += async (_, _) => await LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        if (App.CurrentUser == null) return;

        using var scope = App.Services.CreateScope();
        var notifService = scope.ServiceProvider.GetRequiredService<INotificationService>();
        var notifications = await notifService.GetNotificationsAsync(App.CurrentUser.Id);

        var items = notifications.Select(n => new NotifDisplayItem
        {
            Id = n.Id,
            Message = n.Message,
            Icon = GetIcon(n.Type),
            IconBg = new SolidColorBrush((Color)ColorConverter.ConvertFromString(GetIconBgColor(n.Type))!),
            CardBg = new SolidColorBrush((Color)ColorConverter.ConvertFromString(GetCardBgColor(n.Type))!),
            DateStr = n.CreatedAt.ToString("dd MMMM yyyy", new CultureInfo("ru-RU"))
                + (n.IsRead ? " · Прочитано" : " · Новое"),
            FontW = n.IsRead ? FontWeights.Normal : FontWeights.SemiBold
        }).ToList();

        NotifList.ItemsSource = items;
    }

    private static string GetIcon(string type) => type switch
    {
        "budget_exceeded" => "⚠",
        "budget_warning" => "🔔",
        "recurring" => "🔄",
        _ => "ℹ"
    };

    private static string GetIconBgColor(string type) => type switch
    {
        "budget_exceeded" => "#FF8A80",
        "budget_warning" => "#FFD740",
        "recurring" => "#64B5F6",
        _ => "#E0E0E0"
    };

    private static string GetCardBgColor(string type) => type switch
    {
        "budget_exceeded" => "#FFEAEA",
        "budget_warning" => "#FFFBE6",
        "recurring" => "#E3F2FD",
        _ => "#F5F5F5"
    };

    private async void MarkAllRead_Click(object sender, RoutedEventArgs e)
    {
        if (App.CurrentUser == null) return;

        using var scope = App.Services.CreateScope();
        var notifService = scope.ServiceProvider.GetRequiredService<INotificationService>();
        await notifService.MarkAllAsReadAsync(App.CurrentUser.Id);
        await LoadDataAsync();
    }
}

public class NotifDisplayItem
{
    public int Id { get; set; }
    public string Message { get; set; } = "";
    public string Icon { get; set; } = "";
    public Brush IconBg { get; set; } = Brushes.Gray;
    public Brush CardBg { get; set; } = Brushes.White;
    public string DateStr { get; set; } = "";
    public FontWeight FontW { get; set; } = FontWeights.Normal;
}
