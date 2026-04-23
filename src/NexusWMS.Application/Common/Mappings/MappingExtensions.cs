using NexusWMS.Application.Common.DTOs;
using NexusWMS.Domain.Entities;

namespace NexusWMS.Application.Common.Mappings;

/// <summary>
/// Static mapping helpers that convert domain entities to read-model DTOs.
/// Using explicit mapping avoids runtime reflection overhead and gives compile-time safety.
/// </summary>
public static class MappingExtensions
{
    /// <summary>Maps a <see cref="Warehouse"/> to <see cref="WarehouseDto"/>.</summary>
    public static WarehouseDto ToDto(this Warehouse w) => new(
        w.Id,
        w.Name,
        w.Address.Street,
        w.Address.City,
        w.Address.PostalCode,
        w.Address.Country,
        w.Capacity,
        w.CreatedAt);

    /// <summary>Maps a <see cref="Product"/> to <see cref="ProductDto"/>.</summary>
    public static ProductDto ToDto(this Product p) => new(
        p.Id,
        p.SKU.Value,
        p.Name,
        p.Description,
        p.Barcode,
        p.Weight,
        p.Category,
        p.CreatedAt);

    /// <summary>Maps a <see cref="StockItem"/> to <see cref="StockItemDto"/>.</summary>
    public static StockItemDto ToDto(this StockItem s) => new(
        s.Id,
        s.ProductId,
        s.LocationId,
        s.Quantity.Value,
        s.ReservedQuantity.Value,
        s.AvailableQuantity.Value,
        s.LastUpdated);

    /// <summary>Maps a <see cref="ReceivingOrder"/> to <see cref="ReceivingOrderDto"/>.</summary>
    public static ReceivingOrderDto ToDto(this ReceivingOrder o) => new(
        o.Id,
        o.WarehouseId,
        o.SupplierId,
        o.Status.ToString(),
        o.ExpectedAt,
        o.ReceivedAt,
        [.. o.Lines.Select(l => l.ToDto())]);

    /// <summary>Maps a <see cref="ReceivingOrderLine"/> to <see cref="ReceivingOrderLineDto"/>.</summary>
    public static ReceivingOrderLineDto ToDto(this ReceivingOrderLine l) => new(
        l.Id,
        l.ProductId,
        l.ExpectedQty.Value,
        l.ReceivedQty.Value,
        l.IsComplete);

    /// <summary>Maps a <see cref="PickingOrder"/> to <see cref="PickingOrderDto"/>.</summary>
    public static PickingOrderDto ToDto(this PickingOrder o) => new(
        o.Id,
        o.WarehouseId,
        o.ReferenceNumber,
        o.Status.ToString(),
        o.CreatedAt,
        [.. o.Lines.Select(l => l.ToDto())]);

    /// <summary>Maps a <see cref="PickingOrderLine"/> to <see cref="PickingOrderLineDto"/>.</summary>
    public static PickingOrderLineDto ToDto(this PickingOrderLine l) => new(
        l.Id,
        l.ProductId,
        l.RequestedQty.Value,
        l.PickedQty.Value,
        l.LocationId,
        l.IsComplete);
}
