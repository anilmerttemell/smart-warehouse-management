using SmartWarehouse.Api.Entities;

namespace SmartWarehouse.Api.Repositories;

public interface IProductRepository
{
    IQueryable<Product> Query();
    Task<Product?> GetByIdAsync(int id);
    Task<Product?> GetByIdAsync(int id, string companyId);
    Task AddAsync(Product product);
    Task SaveChangesAsync();
    void MarkModified(Product product);
}
