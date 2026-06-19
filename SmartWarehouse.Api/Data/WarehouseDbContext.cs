using Microsoft.EntityFrameworkCore;
using SmartWarehouse.Api.Entities;

namespace SmartWarehouse.Api.Data;

public class WarehouseDbContext(DbContextOptions<WarehouseDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<WarehouseLocation> WarehouseLocations => Set<WarehouseLocation>();
    public DbSet<InventoryStock> InventoryStocks => Set<InventoryStock>();
    public DbSet<InventoryTransaction> InventoryTransactions => Set<InventoryTransaction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasIndex(x => new { x.CompanyId, x.ProductCode }).IsUnique().HasFilter("[IsDeleted] = 0");
            entity.Property(x => x.CompanyId).HasMaxLength(64).IsRequired();
            entity.Property(x => x.ProductCode).HasMaxLength(40).IsRequired();
            entity.Property(x => x.ProductName).HasMaxLength(160).IsRequired();
            entity.Property(x => x.Category).HasMaxLength(80).IsRequired();
            entity.Property(x => x.Unit).HasMaxLength(20).IsRequired();
            entity.Property(x => x.MinimumStock).HasColumnType("decimal(18,3)");
        });

        modelBuilder.Entity<WarehouseLocation>(entity =>
        {
            entity.HasIndex(x => new { x.CompanyId, x.Zone, x.Aisle, x.Shelf }).IsUnique().HasFilter("[IsDeleted] = 0");
            entity.Property(x => x.CompanyId).HasMaxLength(64).IsRequired();
            entity.Property(x => x.Zone).HasMaxLength(40).IsRequired();
            entity.Property(x => x.Aisle).HasMaxLength(40).IsRequired();
            entity.Property(x => x.Shelf).HasMaxLength(40).IsRequired();
            entity.Property(x => x.CapacityUnit).HasMaxLength(20).IsRequired();
            entity.Property(x => x.Capacity).HasColumnType("decimal(18,3)");
        });

        modelBuilder.Entity<InventoryStock>(entity =>
        {
            entity.HasIndex(x => new { x.CompanyId, x.ProductId, x.WarehouseLocationId }).IsUnique().HasFilter("[IsDeleted] = 0");
            entity.Property(x => x.CompanyId).HasMaxLength(64).IsRequired();
            entity.Property(x => x.Unit).HasMaxLength(20).IsRequired();
            entity.Property(x => x.Quantity).HasColumnType("decimal(18,3)");
        });

        modelBuilder.Entity<InventoryTransaction>(entity =>
        {
            entity.Property(x => x.CompanyId).HasMaxLength(64).IsRequired();
            entity.Property(x => x.Unit).HasMaxLength(20).IsRequired();
            entity.Property(x => x.TransactionType).HasMaxLength(20).IsRequired();
            entity.Property(x => x.Note).HasMaxLength(300);
            entity.Property(x => x.Quantity).HasColumnType("decimal(18,3)");
        });
    }
}
