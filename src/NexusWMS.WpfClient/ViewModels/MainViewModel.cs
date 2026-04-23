using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NexusWMS.ApiClient.Services;
using NexusWMS.WpfClient.Services;

namespace NexusWMS.WpfClient.ViewModels;

public sealed partial class MainViewModel(
    IAuthService auth,
    INavigationService navigation) : ObservableObject
{
    [ObservableProperty] private string _currentUserEmail = "";
    [ObservableProperty] private string _currentPageTitle = "Dashboard";
    [ObservableProperty] private int _selectedMenuIndex;

    public event EventHandler? LogoutRequested;

    public async Task InitializeAsync()
    {
        CurrentUserEmail = await auth.GetEmailAsync() ?? "";
    }

    [RelayCommand]
    private void NavigateToScanReceiving()
    {
        CurrentPageTitle = "Skan przyjęcia";
        SelectedMenuIndex = 0;
        navigation.NavigateTo<Views.ScanReceivingView>();
    }

    [RelayCommand]
    private void NavigateToScanPicking()
    {
        CurrentPageTitle = "Skan kompletacji";
        SelectedMenuIndex = 1;
        navigation.NavigateTo<Views.ScanPickingView>();
    }

    [RelayCommand]
    private void NavigateToStockSearch()
    {
        CurrentPageTitle = "Stan magazynowy";
        SelectedMenuIndex = 2;
        navigation.NavigateTo<Views.StockSearchView>();
    }

    [RelayCommand]
    private async Task LogoutAsync()
    {
        await auth.LogoutAsync();
        LogoutRequested?.Invoke(this, EventArgs.Empty);
    }
}
