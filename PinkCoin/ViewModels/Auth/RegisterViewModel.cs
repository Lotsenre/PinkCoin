using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PinkCoin.Services.Interfaces;
using PinkCoin.ViewModels.Base;

namespace PinkCoin.ViewModels.Auth;

public partial class RegisterViewModel : BaseViewModel
{
    private readonly IAuthService _authService;

    [ObservableProperty] private string _username = string.Empty;
    [ObservableProperty] private string _email = string.Empty;
    [ObservableProperty] private string _password = string.Empty;
    [ObservableProperty] private string _confirmPassword = string.Empty;

    public event Action? RegisterSucceeded;
    public event Action? NavigateToLogin;

    public RegisterViewModel(IAuthService authService)
    {
        _authService = authService;
    }

    [RelayCommand]
    private async Task RegisterAsync()
    {
        ClearError();
        if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Email)
            || string.IsNullOrWhiteSpace(Password) || string.IsNullOrWhiteSpace(ConfirmPassword))
        {
            ErrorMessage = "Заполните все поля";
            return;
        }
        if (Password != ConfirmPassword)
        {
            ErrorMessage = "Пароли не совпадают";
            return;
        }
        if (Password.Length < 6)
        {
            ErrorMessage = "Пароль должен содержать минимум 6 символов";
            return;
        }

        IsLoading = true;
        try
        {
            if (await _authService.EmailExistsAsync(Email))
            {
                ErrorMessage = "Этот email уже зарегистрирован";
                return;
            }
            if (await _authService.UsernameExistsAsync(Username))
            {
                ErrorMessage = "Это имя пользователя уже занято";
                return;
            }

            var user = await _authService.RegisterAsync(Username, Email, Password);
            App.CurrentUser = user;
            RegisterSucceeded?.Invoke();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Ошибка: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private void GoToLogin() => NavigateToLogin?.Invoke();
}
