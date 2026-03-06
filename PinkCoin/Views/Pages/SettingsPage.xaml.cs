using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PinkCoin.Services;
using PinkCoin.Services.Interfaces;

namespace PinkCoin.Views.Pages;

public partial class SettingsPage : Page
{
    public SettingsPage()
    {
        InitializeComponent();
        Loaded += (_, _) => LoadProfile();
    }

    private void LoadProfile()
    {
        if (App.CurrentUser == null) return;
        UsernameBox.Text = App.CurrentUser.Username;
        EmailBox.Text = App.CurrentUser.Email;
        HighlightCurrencyChip(App.CurrentUser.PreferredCurrency);
        HighlightLangChip(LocalizationManager.CurrentLanguage);
    }

    private void HighlightCurrencyChip(string currency)
    {
        var chips = new[] { ChipRub, ChipUsd, ChipEur };
        foreach (var chip in chips)
        {
            var isActive = chip.Tag?.ToString() == currency;
            chip.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString(isActive ? "#E882B4" : "#FFF0F5")!);
            if (chip.Child is TextBlock tb)
                tb.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString(isActive ? "White" : "#C06090")!);
        }
    }

    private void HighlightLangChip(string lang)
    {
        var chips = new[] { ChipRu, ChipEn };
        foreach (var chip in chips)
        {
            var isActive = chip.Tag?.ToString() == lang;
            chip.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString(isActive ? "#E882B4" : "#FFF0F5")!);
            if (chip.Child is TextBlock tb)
                tb.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString(isActive ? "White" : "#C06090")!);
        }
    }

    private async void SaveProfile_Click(object sender, RoutedEventArgs e)
    {
        if (App.CurrentUser == null) return;

        var username = UsernameBox.Text.Trim();
        var email = EmailBox.Text.Trim();

        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(email))
        {
            MessageBox.Show(LocalizationManager.Get("Msg_FillAllFields"),
                LocalizationManager.Get("Msg_Error"), MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        using var scope = App.Services.CreateScope();
        var authService = scope.ServiceProvider.GetRequiredService<IAuthService>();

        App.CurrentUser.Username = username;
        App.CurrentUser.Email = email;

        var db = scope.ServiceProvider.GetRequiredService<PinkCoin.Data.AppDbContext>();
        var user = await db.Users.FindAsync(App.CurrentUser.Id);
        if (user != null)
        {
            user.Username = username;
            user.Email = email;
            await db.SaveChangesAsync();
        }

        MessageBox.Show(LocalizationManager.Get("Msg_ProfileSaved"),
            LocalizationManager.Get("Msg_Success"), MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private async void ChangePassword_Click(object sender, RoutedEventArgs e)
    {
        if (App.CurrentUser == null) return;

        var currentPwd = CurrentPasswordBox.Password;
        var newPwd = NewPasswordBox.Password;
        var confirmPwd = ConfirmPasswordBox.Password;

        if (string.IsNullOrEmpty(currentPwd) || string.IsNullOrEmpty(newPwd))
        {
            MessageBox.Show(LocalizationManager.Get("Msg_FillPasswordFields"),
                LocalizationManager.Get("Msg_Error"), MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (newPwd != confirmPwd)
        {
            MessageBox.Show(LocalizationManager.Get("Msg_PasswordsDoNotMatch"),
                LocalizationManager.Get("Msg_Error"), MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (newPwd.Length < 6)
        {
            MessageBox.Show(LocalizationManager.Get("Msg_PasswordMinLength"),
                LocalizationManager.Get("Msg_Error"), MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (!BCrypt.Net.BCrypt.Verify(currentPwd, App.CurrentUser.PasswordHash))
        {
            MessageBox.Show(LocalizationManager.Get("Msg_WrongCurrentPassword"),
                LocalizationManager.Get("Msg_Error"), MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        using var scope = App.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<PinkCoin.Data.AppDbContext>();
        var user = await db.Users.FindAsync(App.CurrentUser.Id);
        if (user != null)
        {
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPwd);
            await db.SaveChangesAsync();
            App.CurrentUser.PasswordHash = user.PasswordHash;
        }

        CurrentPasswordBox.Password = "";
        NewPasswordBox.Password = "";
        ConfirmPasswordBox.Password = "";

        MessageBox.Show(LocalizationManager.Get("Msg_PasswordChanged"),
            LocalizationManager.Get("Msg_Success"), MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private async void CurrencyChip_Click(object sender, MouseButtonEventArgs e)
    {
        if (sender is not Border border || App.CurrentUser == null) return;

        var currency = border.Tag?.ToString() ?? "RUB";
        HighlightCurrencyChip(currency);

        App.CurrentUser.PreferredCurrency = currency;

        using var scope = App.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<PinkCoin.Data.AppDbContext>();
        var user = await db.Users.FindAsync(App.CurrentUser.Id);
        if (user != null)
        {
            user.PreferredCurrency = currency;
            await db.SaveChangesAsync();
        }
    }

    private void LangChip_Click(object sender, MouseButtonEventArgs e)
    {
        if (sender is not Border border) return;

        var lang = border.Tag?.ToString() ?? "ru";
        LocalizationManager.SetLanguage(lang);
        HighlightLangChip(lang);
    }

    private async void DeleteAccount_Click(object sender, RoutedEventArgs e)
    {
        var result = MessageBox.Show(
            LocalizationManager.Get("Msg_DeleteConfirm"),
            LocalizationManager.Get("Msg_DeleteTitle"),
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);

        if (result != MessageBoxResult.Yes) return;

        using var scope = App.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<PinkCoin.Data.AppDbContext>();
        var user = await db.Users.FindAsync(App.CurrentUser!.Id);
        if (user != null)
        {
            db.Users.Remove(user);
            await db.SaveChangesAsync();
        }

        App.CurrentUser = null;
        var loginWindow = new PinkCoin.Views.Auth.LoginWindow();
        loginWindow.DataContext = App.Services.GetRequiredService<PinkCoin.ViewModels.Auth.LoginViewModel>();
        loginWindow.Show();
        Window.GetWindow(this)?.Close();
    }
}
