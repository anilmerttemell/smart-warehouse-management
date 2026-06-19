namespace SmartWarehouse.Api.Dtos;

public record LocationDto(
    int Id,
    string CompanyId,
    string Zone,
    string Aisle,
    string Shelf,
    decimal Capacity,
    string CapacityUnit,
    DateTime CreatedAt);

public record CreateLocationDto(
    string CompanyId,
    string Zone,
    string Aisle,
    string Shelf,
    decimal Capacity,
    string CapacityUnit);

public record UpdateLocationDto(
    int Id,
    string CompanyId,
    string Zone,
    string Aisle,
    string Shelf,
    decimal Capacity,
    string CapacityUnit);
