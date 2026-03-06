using System.Windows;
using System.Windows.Controls;
using Microsoft.Extensions.DependencyInjection;
using PinkCoin.ViewModels.Auth;

namespace PinkCoin.Views.Auth;

public partial class RegisterWindow : Window
{
    public RegisterWindow()
    {
        InitializeComponent();
        Loaded += OnLoaded;
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        if (DataContext is RegisterViewModel vm)
        {
            vm.RegisterSucceeded += () =>
            {
                var mainWindow = new PinkCoin.Views.MainWindow();
                mainWindow.Show();
                Close();
            };
            vm.NavigateToLogin += () =>
            {
                var loginWindow = new LoginWindow();
                loginWindow.DataContext = App.Services.GetRequiredService<LoginViewModel>();
                loginWindow.Show();
                Close();
            };
        }
    }

    private void PassBox_PasswordChanged(object sender, RoutedEventArgs e)
    {
        if (DataContext is RegisterViewModel vm)
            vm.Password = ((PasswordBox)sender).Password;
    }

    private void ConfirmPassBox_PasswordChanged(object sender, RoutedEventArgs e)
    {
        if (DataContext is RegisterViewModel vm)
            vm.ConfirmPassword = ((PasswordBox)sender).Password;
    }
}
