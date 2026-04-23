using System.Windows;
using NexusWMS.WpfClient.ViewModels;

namespace NexusWMS.WpfClient.Views;

public partial class LoginWindow : Window
{
    public LoginWindow(LoginViewModel vm)
    {
        InitializeComponent();
        DataContext = vm;

        vm.LoginSucceeded += OnLoginSucceeded;
        PasswordBox.Focus();
    }

    private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
    {
        if (DataContext is LoginViewModel vm)
            vm.Password = PasswordBox.Password;
    }

    private void OnLoginSucceeded(object? sender, EventArgs e)
    {
        var mainWindow = App.GetService<MainWindow>();
        mainWindow.Show();
        Close();
    }
}
