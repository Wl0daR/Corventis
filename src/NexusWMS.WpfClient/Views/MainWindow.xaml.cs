using System.Windows;
using System.Windows.Controls;
using NexusWMS.WpfClient.Services;
using NexusWMS.WpfClient.ViewModels;

namespace NexusWMS.WpfClient.Views;

public partial class MainWindow : Window
{
    private readonly MainViewModel _vm;
    private readonly INavigationService _navigation;

    public MainWindow(MainViewModel vm, INavigationService navigation)
    {
        InitializeComponent();
        _vm = vm;
        _navigation = navigation;
        DataContext = vm;

        _navigation.Navigated += OnNavigated;
        vm.LogoutRequested += OnLogoutRequested;

        NavList.SelectionChanged += OnNavSelectionChanged;
    }

    public async Task InitializeAsync()
    {
        await _vm.InitializeAsync();
        // Navigate to first view by default
        _vm.NavigateToScanReceivingCommand.Execute(null);
    }

    private void OnNavigated(object? sender, UserControl view)
    {
        ContentArea.Content = view;
    }

    private void OnNavSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        switch (NavList.SelectedIndex)
        {
            case 0: _vm.NavigateToScanReceivingCommand.Execute(null); break;
            case 1: _vm.NavigateToScanPickingCommand.Execute(null); break;
            case 2: _vm.NavigateToStockSearchCommand.Execute(null); break;
        }
    }

    private void OnLogoutRequested(object? sender, EventArgs e)
    {
        var loginWindow = App.GetService<LoginWindow>();
        loginWindow.Show();
        Close();
    }
}
