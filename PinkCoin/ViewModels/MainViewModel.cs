using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PinkCoin.ViewModels.Base;

namespace PinkCoin.ViewModels;

public partial class MainViewModel : BaseViewModel
{
    [ObservableProperty] private BaseViewModel? _currentPage;
    [ObservableProperty] private string _currentPageName = "Дашборд";
    [ObservableProperty] private int _unreadNotifications;

    public event Action? LogoutRequested;

    [RelayCommand]
    private void NavigateTo(string pageName)
    {
        CurrentPageName = pageName;
    }

    [RelayCommand]
    private void Logout()
    {
        App.CurrentUser = null;
        LogoutRequested?.Invoke();
    }
}
