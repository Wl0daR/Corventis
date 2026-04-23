using System.Windows.Controls;
using System.Windows.Input;
using NexusWMS.WpfClient.ViewModels;

namespace NexusWMS.WpfClient.Views;

public partial class StockSearchView : UserControl
{
    public StockSearchView(StockSearchViewModel vm)
    {
        InitializeComponent();
        DataContext = vm;
    }

    private void Search_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter && DataContext is StockSearchViewModel vm)
            vm.SearchCommand.Execute(null);
    }
}
