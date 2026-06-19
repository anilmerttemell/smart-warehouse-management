namespace SmartWarehouse.Api.Dtos;

public record ProductDto(
    int Id,
    string CompanyId,
    string ProductCode,
    string ProductName,
    string Category,
    string Unit,
    decimal MinimumStock,
    DateTime CreatedAt);

public record CreateProductDto(
    string CompanyId,
    string ProductCode,
    string ProductName,
    string Category,
    string Unit,
    decimal MinimumStock);

public record UpdateProductDto(
    int Id,
    string CompanyId,
    string ProductCode,
    string ProductName,
    string Category,
    string Unit,
    decimal MinimumStock);

public record DeleteDto(int Id, string CompanyId);
