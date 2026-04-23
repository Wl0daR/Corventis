using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NexusWMS.ApiClient.Models;
using NexusWMS.ApiClient.Services;

namespace NexusWMS.WpfClient.ViewModels;

public sealed partial class StockSearchViewModel(IApiClient api) : ObservableObject
{
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SearchCommand))]
    private string _searchQuery = "";

    [ObservableProperty] private string _statusMessage = "";
    [ObservableProperty] private bool _isLoading;
    [ObservableProperty] private StockItemViewModel? _selectedItem;

    public ObservableCollection<StockItemViewModel> StockItems { get; } = [];

    private bool CanSearch => !string.IsNullOrWhiteSpace(SearchQuery) && !IsLoading;

    [RelayCommand(CanExecute = nameof(CanSearch))]
    private async Task SearchAsync()
    {
        IsLoading = true;
        StockItems.Clear();
        SelectedItem = null;
        StatusMessage = "";

        try
        {
            List<StockItemDto> results;

            // If it looks like a SKU (uppercase + digits), try exact product lookup first
            if (SearchQuery.Trim().All(c => char.IsLetterOrDigit(c) || c == '-'))
            {
                var product = await api.GetProductBySkuAsync(SearchQuery.Trim().ToUpper());
                if (product is not null)
                {
                    var stock = await api.GetAsync<List<StockItemDto>>($"api/v1/stock/product/{product.Id}");
                    results = stock ?? [];
                    // Enrich with product data
                    foreach (var s in results)
                    {
                        s.ProductName = product.Name;
                        s.SKU = product.SKU;
                    }
                }
                else
                {
                    results = await api.SearchStockAsync(SearchQuery.Trim());
                }
            }
            else
            {
                results = await api.SearchStockAsync(SearchQuery.Trim());
            }

            foreach (var item in results)
                StockItems.Add(new StockItemViewModel(item));

            StatusMessage = results.Count == 0
                ? "Brak wyników dla podanego zapytania."
                : $"Znaleziono {results.Count} rekordów.";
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

    [RelayCommand]
    private async Task LoadLowStockAsync()
    {
        IsLoading = true;
        StockItems.Clear();
        StatusMessage = "";

        try
        {
            var lowStock = await api.GetLowStockAsync(threshold: 10);
            foreach (var item in lowStock)
            {
                StockItems.Add(new StockItemViewModel(new StockItemDto
                {
                    Id = item.StockItemId,
                    ProductId = item.ProductId,
                    LocationId = item.LocationId,
                    Quantity = item.Quantity,
                    ReservedQuantity = item.ReservedQuantity,
                    AvailableQuantity = item.AvailableQuantity,
                    ProductName = item.ProductName,
                    SKU = item.SKU
                }));
            }
            StatusMessage = $"Alerty niskiego stanu: {lowStock.Count} pozycji.";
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
}

public sealed class StockItemViewModel(StockItemDto dto)
{
    public Guid Id { get; } = dto.Id;
    public string SKU { get; } = dto.SKU;
    public string ProductName { get; } = dto.ProductName;
    public string LocationLabel { get; } = dto.LocationLabel;
    public int Quantity { get; } = dto.Quantity;
    public int ReservedQuantity { get; } = dto.ReservedQuantity;
    public int AvailableQuantity { get; } = dto.AvailableQuantity;
    public DateTime LastUpdated { get; } = dto.LastUpdated;

    public string StockStatus => AvailableQuantity switch
    {
        < 5 => "Krytyczny",
        < 20 => "Niski",
        _ => "OK"
    };

    public string StatusColor => AvailableQuantity switch
    {
        < 5 => "#d32f2f",
        < 20 => "#e65100",
        _ => "#2e7d32"
    };
}
