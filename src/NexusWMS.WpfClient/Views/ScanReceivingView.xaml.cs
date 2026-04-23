using System.Windows.Controls;
using System.Windows.Input;
using NexusWMS.WpfClient.ViewModels;

namespace NexusWMS.WpfClient.Views;

public partial class ScanReceivingView : UserControl
{
    public ScanReceivingView(ScanReceivingViewModel vm)
    {
        InitializeComponent();
        DataContext = vm;
    }

    private void OrderId_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter && DataContext is ScanReceivingViewModel vm)
            vm.LoadOrderCommand.Execute(null);
    }

    private void Sku_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter && DataContext is ScanReceivingViewModel vm)
            vm.ReceiveItemCommand.Execute(null);
    }
}
