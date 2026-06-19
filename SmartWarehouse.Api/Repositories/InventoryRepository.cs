using Microsoft.EntityFrameworkCore;
using SmartWarehouse.Api.Data;
using SmartWarehouse.Api.Entities;

namespace SmartWarehouse.Api.Repositories;

public class InventoryRepository(WarehouseDbContext context) : IInventoryRepository
{
    public IQueryable<InventoryStock> QueryStocks() => context.InventoryStocks
        .AsNoTracking()
        .Include(x => x.Product)
        .Include(x => x.WarehouseLocation)
        .Where(x => !x.IsDeleted && !x.Product.IsDeleted && !x.WarehouseLocation.IsDeleted);

    public IQueryable<InventoryTransaction> QueryTransactions() => context.InventoryTransactions
        .AsNoTracking()
        .Include(x => x.Product)
        .Include(x => x.WarehouseLocation)
        .Where(x => !x.IsDeleted && !x.Product.IsDeleted && !x.WarehouseLocation.IsDeleted);

    public IQueryable<Product> QueryProducts() => context.Products.AsNoTracking().Where(x => !x.IsDeleted);

    public IQueryable<WarehouseLocation> QueryLocations() => context.WarehouseLocations.AsNoTracking().Where(x => !x.IsDeleted);

    public Task<InventoryStock?> GetStockAsync(int productId, int locationId, string companyId) =>
        context.InventoryStocks.FirstOrDefaultAsync(x =>
            x.ProductId == productId &&
            x.WarehouseLocationId == locationId &&
            x.CompanyId == companyId &&
            !x.IsDeleted);

    public async Task AddStockAsync(InventoryStock stock) => await context.InventoryStocks.AddAsync(stock);

    public async Task AddTransactionAsync(InventoryTransaction transaction) =>
        await context.InventoryTransactions.AddAsync(transaction);

    public Task<Product?> GetProductAsync(int id, string companyId) =>
        context.Products.FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted);

    public Task<WarehouseLocation?> GetLocationAsync(int id, string companyId) =>
        context.WarehouseLocations.FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted);

    public Task SaveChangesAsync() => context.SaveChangesAsync();

    public void MarkModified(InventoryStock stock) => context.Entry(stock).State = EntityState.Modified;
}
