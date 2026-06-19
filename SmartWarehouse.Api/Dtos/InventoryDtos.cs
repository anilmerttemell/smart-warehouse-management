namespace SmartWarehouse.Api.Dtos;

public record StockListItemDto(
    int Id,
    string CompanyId,
    int ProductId,
    string ProductCode,
    string ProductName,
    string Category,
    int WarehouseLocationId,
    string LocationLabel,
    decimal Quantity,
    string Unit,
    decimal MinimumStock,
    bool IsBelowMinimum);

public record InventoryTransactionDto(
    int Id,
    string CompanyId,
    int ProductId,
    string ProductCode,
    string ProductName,
    int WarehouseLocationId,
    string LocationLabel,
    decimal Quantity,
    string Unit,
    string TransactionType,
    string Note,
    DateTime CreatedAt);

public record MoveStockDto(
    string CompanyId,
    int ProductId,
    int WarehouseLocationId,
    decimal Quantity,
    string Unit,
    string Note);

public record DashboardSummaryDto(
    int ProductCount,
    int LocationCount,
    int TotalStockRows,
    int LowStockCount,
    decimal TotalQuantity);
