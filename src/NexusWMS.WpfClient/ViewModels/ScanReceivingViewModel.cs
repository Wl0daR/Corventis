using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NexusWMS.ApiClient.Models;
using NexusWMS.ApiClient.Services;

namespace NexusWMS.WpfClient.ViewModels;

public sealed partial class ScanReceivingViewModel(IApiClient api) : ObservableObject
{
    // ── Order lookup ─────────────────────────────────────────────────────────

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(LoadOrderCommand))]
    private string _orderIdInput = "";

    [ObservableProperty] private ReceivingOrderDto? _currentOrder;
    [ObservableProperty] private string _statusMessage = "";
    [ObservableProperty] private bool _isLoading;

    public ObservableCollection<ReceivingOrderLineViewModel> Lines { get; } = [];

    // ── Scanning ─────────────────────────────────────────────────────────────

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(ReceiveItemCommand))]
    private string _skuInput = "";

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(ReceiveItemCommand))]
    private int _receiveQty = 1;

    [ObservableProperty] private ReceivingOrderLineViewModel? _selectedLine;

    // ── Commands ─────────────────────────────────────────────────────────────

    private bool CanLoadOrder => !string.IsNullOrWhiteSpace(OrderIdInput) && !IsLoading;

    [RelayCommand(CanExecute = nameof(CanLoadOrder))]
    private async Task LoadOrderAsync()
    {
        StatusMessage = "";
        IsLoading = true;
        Lines.Clear();
        SelectedLine = null;

        try
        {
            if (!Guid.TryParse(OrderIdInput.Trim(), out var id))
            {
                StatusMessage = "Nieprawidłowy format ID zamówienia.";
                return;
            }

            var order = await api.GetReceivingOrderAsync(id);
            if (order is null)
            {
                StatusMessage = "Zamówienie nie znalezione.";
                return;
            }

            CurrentOrder = order;
            foreach (var line in order.Lines)
                Lines.Add(new ReceivingOrderLineViewModel(line));

            StatusMessage = $"Załadowano zamówienie — {order.Lines.Count} pozycji.";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Błąd: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    private bool CanReceiveItem =>
        CurrentOrder is not null &&
        CurrentOrder.Status is "Pending" or "InProgress" &&
        !string.IsNullOrWhiteSpace(SkuInput) &&
        ReceiveQty > 0 &&
        !IsLoading;

    [RelayCommand(CanExecute = nameof(CanReceiveItem))]
    private async Task ReceiveItemAsync()
    {
        if (CurrentOrder is null) return;

        // Find line by SKU
        var line = Lines.FirstOrDefault(l =>
            l.SKU.Equals(SkuInput.Trim(), StringComparison.OrdinalIgnoreCase));

        if (line is null)
        {
            StatusMessage = $"SKU '{SkuInput}' nie znalezione w tym zamówieniu.";
            return;
        }

        if (line.IsComplete)
        {
            StatusMessage = $"Pozycja '{line.SKU}' jest już w pełni przyjęta.";
            return;
        }

        IsLoading = true;
        try
        {
            await api.ReceiveItemAsync(CurrentOrder.Id,
                new ReceiveItemRequest { ProductId = line.ProductId, ReceivedQty = ReceiveQty });

            // Refresh order
            var updated = await api.GetReceivingOrderAsync(CurrentOrder.Id);
            if (updated is not null)
            {
                CurrentOrder = updated;
                Lines.Clear();
                foreach (var l in updated.Lines)
                    Lines.Add(new ReceivingOrderLineViewModel(l));
            }

            StatusMessage = $"✔ Przyjęto {ReceiveQty} szt. SKU: {SkuInput}";
            SkuInput = "";
            ReceiveQty = 1;
        }
        catch (Exception ex)
        {
            StatusMessage = $"Błąd przyjęcia: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    private bool CanComplete =>
        CurrentOrder is not null &&
        CurrentOrder.Status is "Pending" or "InProgress" &&
        !IsLoading;

    [RelayCommand(CanExecute = nameof(CanComplete))]
    private async Task CompleteOrderAsync()
    {
        if (CurrentOrder is null) return;
        IsLoading = true;
        try
        {
            await api.CompleteReceivingOrderAsync(CurrentOrder.Id);
            StatusMessage = "✔ Przyjęcie zakończone pomyślnie.";
            CurrentOrder = null;
            Lines.Clear();
            OrderIdInput = "";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Błąd: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    // Trigger CanExecute refresh when CurrentOrder changes
    partial void OnCurrentOrderChanged(ReceivingOrderDto? value)
    {
        ReceiveItemCommand.NotifyCanExecuteChanged();
        CompleteOrderCommand.NotifyCanExecuteChanged();
    }
}

public sealed partial class ReceivingOrderLineViewModel : ObservableObject
{
    public Guid Id { get; }
    public Guid ProductId { get; }
    public string ProductName { get; }
    public string SKU { get; }
    public int ExpectedQty { get; }

    [ObservableProperty] private int _receivedQty;
    [ObservableProperty] private bool _isComplete;

    public ReceivingOrderLineViewModel(ReceivingOrderLineDto dto)
    {
        Id = dto.Id;
        ProductId = dto.ProductId;
        ProductName = dto.ProductName;
        SKU = dto.SKU;
        ExpectedQty = dto.ExpectedQty;
        ReceivedQty = dto.ReceivedQty;
        IsComplete = dto.IsComplete;
    }

    public int RemainingQty => Math.Max(0, ExpectedQty - ReceivedQty);
    public double Progress => ExpectedQty == 0 ? 0 : (double)ReceivedQty / ExpectedQty * 100;
}
