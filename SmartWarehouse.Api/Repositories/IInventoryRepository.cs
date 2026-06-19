using SmartWarehouse.Api.Entities;

namespace SmartWarehouse.Api.Repositories;

public interface IInventoryRepository
{
    IQueryable<InventoryStock> QueryStocks();
    IQueryable<InventoryTransaction> QueryTransactions();
    IQueryable<Product> QueryProducts();
    IQueryable<WarehouseLocation> QueryLocations();
    Task<InventoryStock?> GetStockAsync(int productId, int locationId, string companyId);
    Task AddStockAsync(InventoryStock stock);
    Task AddTransactionAsync(InventoryTransaction transaction);
    Task<Product?> GetProductAsync(int id, string companyId);
    Task<WarehouseLocation?> GetLocationAsync(int id, string companyId);
    Task SaveChangesAsync();
    void MarkModified(InventoryStock stock);
}
