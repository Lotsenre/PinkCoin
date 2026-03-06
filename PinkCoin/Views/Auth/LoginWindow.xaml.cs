using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Microsoft.Extensions.DependencyInjection;
using PinkCoin.ViewModels.Auth;
using PinkCoin.Views.Dialogs;

namespace PinkCoin.Views.Auth;

public partial class LoginWindow : Window
{
    public LoginWindow()
    {
        InitializeComponent();
        Loaded += OnLoaded;
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        if (DataContext is LoginViewModel vm)
        {
            vm.LoginSucceeded += () =>
            {
                var mainWindow = new PinkCoin.Views.MainWindow();
                mainWindow.Show();
                Close();
            };
            vm.NavigateToRegister += () =>
            {
                var regWindow = new RegisterWindow();
                regWindow.DataContext = App.Services.GetRequiredService<RegisterViewModel>();
                regWindow.Show();
                Close();
            };
        }
    }

    private void PassBox_PasswordChanged(object sender, RoutedEventArgs e)
    {
        if (DataContext is LoginViewModel vm)
            vm.Password = ((PasswordBox)sender).Password;
    }

    private void ForgotPassword_Click(object sender, MouseButtonEventArgs e)
    {
        var dialog = new ForgotPasswordDialog { Owner = this };
        dialog.ShowDialog();
    }
}
