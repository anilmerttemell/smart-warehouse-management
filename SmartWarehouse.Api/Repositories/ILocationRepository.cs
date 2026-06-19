using SmartWarehouse.Api.Entities;

namespace SmartWarehouse.Api.Repositories;

public interface ILocationRepository
{
    IQueryable<WarehouseLocation> Query();
    Task<WarehouseLocation?> GetByIdAsync(int id);
    Task<WarehouseLocation?> GetByIdAsync(int id, string companyId);
    Task AddAsync(WarehouseLocation location);
    Task SaveChangesAsync();
    void MarkModified(WarehouseLocation location);
}
