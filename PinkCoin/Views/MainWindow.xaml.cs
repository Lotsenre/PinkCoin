using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Microsoft.Extensions.DependencyInjection;
using PinkCoin.Services.Interfaces;
using PinkCoin.Views.Pages;

namespace PinkCoin.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        Loaded += async (_, _) =>
        {
            NavigateToPage("Dashboard");
            await UpdateBadgeAsync();
        };
    }

    private void NavTab_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is string pageName)
        {
            // Update active tab style
            foreach (var child in NavPanel.Children)
            {
                if (child is Button b)
                    b.Style = (Style)FindResource("NavButton");
            }
            btn.Style = (Style)FindResource("NavButtonActive");

            NavigateToPage(pageName);
        }
    }

    public void NavigateToPage(string pageName)
    {
        Page? page = pageName switch
        {
            "Dashboard" => new DashboardPage(),
            "Accounts" => new AccountsPage(),
            "Transactions" => new TransactionsPage(),
            "Transfers" => new TransfersPage(),
            "Categories" => new CategoriesPage(),
            "Budget" => new BudgetPage(),
            "Recurring" => new RecurringPage(),
            "Notifications" => new NotificationsPage(),
            "Reports" => new ReportsPage(),
            "Settings" => new SettingsPage(),
            _ => null
        };

        if (page != null)
            ContentFrame.Navigate(page);

        // Update nav tab styles
        foreach (var child in NavPanel.Children)
        {
            if (child is Button b)
            {
                b.Style = (Style)FindResource("NavButton");
                if (b.Tag is string s && s == pageName)
                    b.Style = (Style)FindResource("NavButtonActive");
            }
        }
    }

    private void Bell_Click(object sender, MouseButtonEventArgs e)
    {
        // Navigate to notifications
        foreach (var child in NavPanel.Children)
        {
            if (child is Button b)
            {
                b.Style = (Style)FindResource("NavButton");
                if (b.Tag is string s && s == "Notifications")
                    b.Style = (Style)FindResource("NavButtonActive");
            }
        }
        NavigateToPage("Notifications");
    }

    private async Task UpdateBadgeAsync()
    {
        try
        {
            using var scope = App.Services.CreateScope();
            var notifService = scope.ServiceProvider.GetRequiredService<INotificationService>();
            var count = await notifService.GetUnreadCountAsync(App.CurrentUser?.Id ?? 0);
            if (count > 0)
            {
                BadgeBorder.Visibility = Visibility.Visible;
                BadgeCount.Text = count.ToString();
            }
            else
            {
                BadgeBorder.Visibility = Visibility.Collapsed;
            }
        }
        catch { /* ignore on startup */ }
    }
}
