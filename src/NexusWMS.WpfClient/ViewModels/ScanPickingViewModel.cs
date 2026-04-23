using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NexusWMS.ApiClient.Models;
using NexusWMS.ApiClient.Services;

namespace NexusWMS.WpfClient.ViewModels;

public sealed partial class ScanPickingViewModel(IApiClient api) : ObservableObject
{
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(LoadOrderCommand))]
    private string _orderIdInput = "";

    [ObservableProperty] private PickingOrderDto? _currentOrder;
    [ObservableProperty] private string _statusMessage = "";
    [ObservableProperty] private bool _isLoading;
    [ObservableProperty] private PickingOrderLineViewModel? _selectedLine;

    public ObservableCollection<PickingOrderLineViewModel> Lines { get; } = [];

    // ── Scan fields ──────────────────────────────────────────────────────────

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(ConfirmPickCommand))]
    private string _locationInput = "";

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(ConfirmPickCommand))]
    private string _skuInput = "";

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(ConfirmPickCommand))]
    private int _pickQty = 1;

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
                // Try reference number lookup
                var orders = await api.GetOpenPickingOrdersAsync();
                var byRef = orders.FirstOrDefault(o =>
                    o.ReferenceNumber.Equals(OrderIdInput.Trim(), StringComparison.OrdinalIgnoreCase));
                if (byRef is null)
                {
                    StatusMessage = "Zamówienie kompletacji nie znalezione.";
                    return;
                }
                id = byRef.Id;
            }

            var order = await api.GetPickingOrderAsync(id);
            if (order is null)
            {
                StatusMessage = "Zamówienie nie znalezione.";
                return;
            }

            CurrentOrder = order;
            foreach (var line in order.Lines)
                Lines.Add(new PickingOrderLineViewModel(line));

            StatusMessage = $"Załadowano '{order.ReferenceNumber}' — {order.Lines.Count} pozycji.";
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

    private bool CanConfirmPick =>
        CurrentOrder is not null &&
        CurrentOrder.Status is "Pending" or "InProgress" &&
        !string.IsNullOrWhiteSpace(SkuInput) &&
        PickQty > 0 &&
        !IsLoading;

    [RelayCommand(CanExecute = nameof(CanConfirmPick))]
    private async Task ConfirmPickAsync()
    {
        if (CurrentOrder is null) return;

        var line = Lines.FirstOrDefault(l =>
            l.SKU.Equals(SkuInput.Trim(), StringComparison.OrdinalIgnoreCase) && !l.IsComplete);

        if (line is null)
        {
            StatusMessage = $"SKU '{SkuInput}' nie znalezione lub już skompletowane.";
            return;
        }

        IsLoading = true;
        try
        {
            await api.PickItemAsync(CurrentOrder.Id,
                new PickItemRequest
                {
                    LineId = line.Id,
                    PickedQty = PickQty,
                    LocationId = line.LocationId
                });

            var updated = await api.GetPickingOrderAsync(CurrentOrder.Id);
            if (updated is not null)
            {
                CurrentOrder = updated;
                Lines.Clear();
                foreach (var l in updated.Lines)
                    Lines.Add(new PickingOrderLineViewModel(l));
            }

            StatusMessage = $"✔ Pobrano {PickQty} szt. SKU: {SkuInput}";
            SkuInput = "";
            LocationInput = "";
            PickQty = 1;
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
            await api.CompletePickingOrderAsync(CurrentOrder.Id);
            StatusMessage = "✔ Kompletacja zakończona pomyślnie.";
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

    partial void OnCurrentOrderChanged(PickingOrderDto? value)
    {
        ConfirmPickCommand.NotifyCanExecuteChanged();
        CompleteOrderCommand.NotifyCanExecuteChanged();
    }
}

public sealed partial class PickingOrderLineViewModel : ObservableObject
{
    public Guid Id { get; }
    public Guid ProductId { get; }
    public Guid LocationId { get; }
    public string ProductName { get; }
    public string SKU { get; }
    public string LocationLabel { get; }
    public int RequestedQty { get; }

    [ObservableProperty] private int _pickedQty;
    [ObservableProperty] private bool _isComplete;
    [ObservableProperty] private bool _isChecked;

    public PickingOrderLineViewModel(PickingOrderLineDto dto)
    {
        Id = dto.Id;
        ProductId = dto.ProductId;
        LocationId = dto.LocationId;
        ProductName = dto.ProductName;
        SKU = dto.SKU;
        LocationLabel = dto.LocationLabel;
        RequestedQty = dto.RequestedQty;
        PickedQty = dto.PickedQty;
        IsComplete = dto.IsComplete;
        IsChecked = dto.IsComplete;
    }

    public int RemainingQty => Math.Max(0, RequestedQty - PickedQty);
    public double Progress => RequestedQty == 0 ? 0 : (double)PickedQty / RequestedQty * 100;
}
