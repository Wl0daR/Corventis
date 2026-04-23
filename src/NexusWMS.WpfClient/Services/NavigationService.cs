using System.Windows.Controls;

namespace NexusWMS.WpfClient.Services;

public interface INavigationService
{
    void NavigateTo<TView>() where TView : UserControl;
    void NavigateTo(UserControl view);
    event EventHandler<UserControl>? Navigated;
}

public sealed class NavigationService(IServiceProvider services) : INavigationService
{
    public event EventHandler<UserControl>? Navigated;

    public void NavigateTo<TView>() where TView : UserControl
    {
        var view = (UserControl)services.GetService(typeof(TView))!;
        Navigated?.Invoke(this, view);
    }

    public void NavigateTo(UserControl view) => Navigated?.Invoke(this, view);
}
