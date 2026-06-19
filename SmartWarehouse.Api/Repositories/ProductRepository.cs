using Microsoft.EntityFrameworkCore;
using SmartWarehouse.Api.Data;
using SmartWarehouse.Api.Entities;

namespace SmartWarehouse.Api.Repositories;

public class ProductRepository(WarehouseDbContext context) : IProductRepository
{
    public IQueryable<Product> Query() => context.Products.AsNoTracking().Where(x => !x.IsDeleted);

    public Task<Product?> GetByIdAsync(int id) =>
        context.Products.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

    public Task<Product?> GetByIdAsync(int id, string companyId) =>
        context.Products.FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted);

    public async Task AddAsync(Product product) => await context.Products.AddAsync(product);

    public Task SaveChangesAsync() => context.SaveChangesAsync();

    public void MarkModified(Product product) => context.Entry(product).State = EntityState.Modified;
}
