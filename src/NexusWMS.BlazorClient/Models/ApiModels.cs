namespace NexusWMS.BlazorClient.Models;

// ── Generic API envelope ────────────────────────────────────────────────────

public sealed class ApiResponse<T>
{
    public bool Success { get; set; }
    public T? Data { get; set; }
    public string[] Errors { get; set; } = [];
}

// ── Auth ────────────────────────────────────────────────────────────────────

public sealed class LoginRequest { public string Email { get; set; } = ""; public string Password { get; set; } = ""; }
public sealed class RegisterRequest { public string Email { get; set; } = ""; public string Password { get; set; } = ""; public string DisplayName { get; set; } = ""; }
public sealed class TokenResponse { public string AccessToken { get; set; } = ""; public DateTime ExpiresAt { get; set; } }

// ── Paging ──────────────────────────────────────────────────────────────────

public sealed class PagedResult<T>
{
    public List<T> Items { get; set; } = [];
    public int TotalCount { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalPages { get; set; }
    public bool HasPreviousPage { get; set; }
    public bool HasNextPage { get; set; }
}

// ── Warehouse ───────────────────────────────────────────────────────────────

public sealed class WarehouseDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = "";
    public string Street { get; set; } = "";
    public string City { get; set; } = "";
    public string PostalCode { get; set; } = "";
    public string Country { get; set; } = "";
    public decimal Capacity { get; set; }
    public DateTime CreatedAt { get; set; }
}

public sealed class CreateWarehouseRequest
{
    public string Name { get; set; } = "";
    public string Street { get; set; } = "";
    public string City { get; set; } = "";
    public string PostalCode { get; set; } = "";
    public string Country { get; set; } = "";
    public decimal Capacity { get; set; }
}

public sealed class UpdateWarehouseRequest
{
    public Guid Id { get; set; }
    public string Name { get; set; } = "";
    public string Street { get; set; } = "";
    public string City { get; set; } = "";
    public string PostalCode { get; set; } = "";
    public string Country { get; set; } = "";
}

// ── Product ─────────────────────────────────────────────────────────────────

public sealed class ProductDto
{
    public Guid Id { get; set; }
    public string SKU { get; set; } = "";
    public string Name { get; set; } = "";
    public string? Description { get; set; }
    public string Barcode { get; set; } = "";
    public decimal Weight { get; set; }
    public string Category { get; set; } = "";
    public DateTime CreatedAt { get; set; }
}

public sealed class CreateProductRequest
{
    public string SKU { get; set; } = "";
    public string Name { get; set; } = "";
    public string? Description { get; set; }
    public string Barcode { get; set; } = "";
    public decimal Weight { get; set; }
    public string Category { get; set; } = "";
}

public sealed class UpdateProductRequest
{
    public Guid Id { get; set; }
    public string Name { get; set; } = "";
    public string? Description { get; set; }
    public decimal Weight { get; set; }
    public string Category { get; set; } = "";
}

// ── Stock ────────────────────────────────────────────────────────────────────

public sealed class StockItemDto
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public Guid LocationId { get; set; }
    public int Quantity { get; set; }
    public int ReservedQuantity { get; set; }
    public int AvailableQuantity { get; set; }
    public DateTime LastUpdated { get; set; }
    // Enriched client-side for display
    public string ProductName { get; set; } = "";
    public string SKU { get; set; } = "";
}

public sealed class LowStockItemDto
{
    public Guid StockItemId { get; set; }
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = "";
    public string SKU { get; set; } = "";
    public Guid LocationId { get; set; }
    public int Quantity { get; set; }
    public int ReservedQuantity { get; set; }
    public int AvailableQuantity { get; set; }
}

// ── Receiving Orders ─────────────────────────────────────────────────────────

public sealed class ReceivingOrderDto
{
    public Guid Id { get; set; }
    public Guid WarehouseId { get; set; }
    public Guid SupplierId { get; set; }
    public string Status { get; set; } = "";
    public DateTime ExpectedAt { get; set; }
    public DateTime? ReceivedAt { get; set; }
    public List<ReceivingOrderLineDto> Lines { get; set; } = [];
}

public sealed class ReceivingOrderLineDto
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = "";
    public int ExpectedQty { get; set; }
    public int ReceivedQty { get; set; }
    public bool IsComplete { get; set; }
    // UI state
    public int InputQty { get; set; }
}

public sealed class CreateReceivingOrderRequest
{
    public Guid WarehouseId { get; set; }
    public Guid SupplierId { get; set; }
    public DateTime ExpectedAt { get; set; } = DateTime.UtcNow.AddDays(1);
    public List<CreateReceivingLineItem> Lines { get; set; } = [];
}

public sealed class CreateReceivingLineItem { public Guid ProductId { get; set; } public int ExpectedQty { get; set; } }

public sealed class ReceiveItemRequest { public Guid ProductId { get; set; } public int ReceivedQty { get; set; } }

// ── Picking Orders ────────────────────────────────────────────────────────────

public sealed class PickingOrderDto
{
    public Guid Id { get; set; }
    public Guid WarehouseId { get; set; }
    public string ReferenceNumber { get; set; } = "";
    public string Status { get; set; } = "";
    public DateTime CreatedAt { get; set; }
    public List<PickingOrderLineDto> Lines { get; set; } = [];
}

public sealed class PickingOrderLineDto
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = "";
    public int RequestedQty { get; set; }
    public int PickedQty { get; set; }
    public Guid LocationId { get; set; }
    public bool IsComplete { get; set; }
    // UI state
    public bool Checked { get; set; }
    public int InputQty { get; set; }
}

public sealed class CreatePickingOrderRequest
{
    public Guid WarehouseId { get; set; }
    public string ReferenceNumber { get; set; } = "";
    public List<CreatePickingLineItem> Lines { get; set; } = [];
}

public sealed class CreatePickingLineItem { public Guid ProductId { get; set; } public int RequestedQty { get; set; } public Guid LocationId { get; set; } }

public sealed class PickItemRequest { public Guid LineId { get; set; } public int PickedQty { get; set; } public Guid LocationId { get; set; } }

// ── Dashboard ─────────────────────────────────────────────────────────────────

public sealed class DashboardKpis
{
    public int WarehouseCount { get; set; }
    public int ProductCount { get; set; }
    public int OpenOrdersCount { get; set; }
    public int StockAlertCount { get; set; }
}
