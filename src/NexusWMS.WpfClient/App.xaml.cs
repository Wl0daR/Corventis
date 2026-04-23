using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NexusWMS.ApiClient;
using NexusWMS.ApiClient.Services;
using NexusWMS.WpfClient.Services;
using NexusWMS.WpfClient.ViewModels;
using NexusWMS.WpfClient.Views;
using System.Windows;

namespace NexusWMS.WpfClient;

public partial class App : Application
{
    private static IHost? _host;

    public static T GetService<T>() where T : notnull
        => _host!.Services.GetRequiredService<T>();

    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        _host = Host.CreateDefaultBuilder()
            .ConfigureServices(services =>
            {
                // ── API base URL ─────────────────────────────────────────────
                const string apiBaseUrl = "http://localhost:5083/";

                // ── Shared API client library ────────────────────────────────
                services.AddNexusApiClient(apiBaseUrl);

                // ── WPF-specific token store (DPAPI) ─────────────────────────
                // Override the token store with DPAPI implementation
                services.AddSingleton<ITokenStore, DpapiTokenStore>();

                // Re-register auth service after token store override
                services.AddScoped<IAuthService, AuthService>();

                // ── Navigation ───────────────────────────────────────────────
                services.AddSingleton<INavigationService, NavigationService>(sp =>
                    new NavigationService(sp));

                // ── ViewModels ───────────────────────────────────────────────
                services.AddTransient<LoginViewModel>();
                services.AddTransient<MainViewModel>();
                services.AddTransient<ScanReceivingViewModel>();
                services.AddTransient<ScanPickingViewModel>();
                services.AddTransient<StockSearchViewModel>();

                // ── Views ────────────────────────────────────────────────────
                services.AddTransient<LoginWindow>();
                services.AddTransient<MainWindow>();
                services.AddTransient<ScanReceivingView>();
                services.AddTransient<ScanPickingView>();
                services.AddTransient<StockSearchView>();
            })
            .Build();

        await _host.StartAsync();

        // Check authentication — show login or main window
        var auth = GetService<IAuthService>();
        if (await auth.IsAuthenticatedAsync())
        {
            var mainWindow = GetService<MainWindow>();
            await mainWindow.InitializeAsync();
            mainWindow.Show();
        }
        else
        {
            var loginWindow = GetService<LoginWindow>();
            loginWindow.Show();
        }
    }

    protected override async void OnExit(ExitEventArgs e)
    {
        if (_host is not null)
        {
            await _host.StopAsync();
            _host.Dispose();
        }
        base.OnExit(e);
    }
}
