using Microsoft.EntityFrameworkCore;
using SmartWarehouse.Api.Data;
using SmartWarehouse.Api.Entities;

namespace SmartWarehouse.Api.Repositories;

public class LocationRepository(WarehouseDbContext context) : ILocationRepository
{
    public IQueryable<WarehouseLocation> Query() => context.WarehouseLocations.AsNoTracking().Where(x => !x.IsDeleted);

    public Task<WarehouseLocation?> GetByIdAsync(int id) =>
        context.WarehouseLocations.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

    public Task<WarehouseLocation?> GetByIdAsync(int id, string companyId) =>
        context.WarehouseLocations.FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted);

    public async Task AddAsync(WarehouseLocation location) => await context.WarehouseLocations.AddAsync(location);

    public Task SaveChangesAsync() => context.SaveChangesAsync();

    public void MarkModified(WarehouseLocation location) => context.Entry(location).State = EntityState.Modified;
}
