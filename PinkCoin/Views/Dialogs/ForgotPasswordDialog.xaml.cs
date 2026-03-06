using System.Windows;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PinkCoin.Data;

namespace PinkCoin.Views.Dialogs;

public partial class ForgotPasswordDialog : Window
{
    private int _foundUserId;

    public ForgotPasswordDialog()
    {
        InitializeComponent();
    }

    private async void FindAccount_Click(object sender, RoutedEventArgs e)
    {
        ErrorText.Text = "";
        var email = EmailBox.Text.Trim();

        if (string.IsNullOrEmpty(email))
        {
            ErrorText.Text = "Введите email";
            return;
        }

        using var scope = App.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var user = await db.Users.FirstOrDefaultAsync(u => u.Email == email);

        if (user == null)
        {
            ErrorText.Text = "Аккаунт с таким email не найден";
            return;
        }

        _foundUserId = user.Id;
        FoundUserText.Text = $"Аккаунт найден: {user.Username}";
        Step1Panel.Visibility = Visibility.Collapsed;
        Step2Panel.Visibility = Visibility.Visible;
    }

    private async void ResetPassword_Click(object sender, RoutedEventArgs e)
    {
        ErrorText.Text = "";
        var newPwd = NewPassBox.Password;
        var confirmPwd = ConfirmPassBox.Password;

        if (string.IsNullOrEmpty(newPwd))
        {
            ErrorText.Text = "Введите новый пароль";
            return;
        }

        if (newPwd.Length < 6)
        {
            ErrorText.Text = "Пароль должен быть не менее 6 символов";
            return;
        }

        if (newPwd != confirmPwd)
        {
            ErrorText.Text = "Пароли не совпадают";
            return;
        }

        using var scope = App.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var user = await db.Users.FindAsync(_foundUserId);

        if (user != null)
        {
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPwd);
            await db.SaveChangesAsync();
        }

        MessageBox.Show("Пароль успешно изменён! Теперь вы можете войти.", "Успех",
            MessageBoxButton.OK, MessageBoxImage.Information);
        Close();
    }
}
