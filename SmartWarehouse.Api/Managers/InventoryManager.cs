using Microsoft.EntityFrameworkCore;
using SmartWarehouse.Api.Dtos;
using SmartWarehouse.Api.Entities;
using SmartWarehouse.Api.Repositories;

namespace SmartWarehouse.Api.Managers;

public class InventoryManager(IInventoryRepository repository) : IInventoryManager
{
    public async Task<ApiResult<PagedResult<StockListItemDto>>> GetPagedStocksAsync(string companyId, int page, int pageSize, string? search, string? unit)
    {
        if (!ValidationHelper.HasCompanyId(companyId))
        {
            return ApiResult<PagedResult<StockListItemDto>>.Fail("CompanyId zorunludur.", "MissingCompanyId");
        }

        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = repository.QueryStocks().Where(x => x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(x =>
                x.Product.ProductName.Contains(search) ||
                x.Product.ProductCode.Contains(search) ||
                x.WarehouseLocation.Zone.Contains(search) ||
                x.WarehouseLocation.Shelf.Contains(search));
        }

        if (!string.IsNullOrWhiteSpace(unit))
        {
            query = query.Where(x => x.Unit == unit);
        }

        var totalCount = await query.CountAsync();
        var stocks = await query
            .OrderBy(x => x.Product.ProductName)
            .ThenBy(x => x.WarehouseLocation.Zone)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => ToStockDto(x))
            .ToListAsync();

        return ApiResult<PagedResult<StockListItemDto>>.Ok(new PagedResult<StockListItemDto>
        {
            Data = stocks,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize,
            TotalPages = (int)Math.Ceiling((double)totalCount / pageSize)
        });
    }

    public async Task<ApiResult<IReadOnlyList<InventoryTransactionDto>>> GetRecentTransactionsAsync(string companyId)
    {
        if (!ValidationHelper.HasCompanyId(companyId))
        {
            return ApiResult<IReadOnlyList<InventoryTransactionDto>>.Fail("CompanyId zorunludur.", "MissingCompanyId");
        }

        var transactions = await repository.QueryTransactions()
            .Where(x => x.CompanyId == companyId)
            .OrderByDescending(x => x.CreatedAt)
            .Take(12)
            .Select(x => new InventoryTransactionDto(
                x.Id,
                x.CompanyId,
                x.ProductId,
                x.Product.ProductCode,
                x.Product.ProductName,
                x.WarehouseLocationId,
                x.WarehouseLocation.Zone + "-" + x.WarehouseLocation.Aisle + "-" + x.WarehouseLocation.Shelf,
                x.Quantity,
                x.Unit,
                x.TransactionType,
                x.Note,
                x.CreatedAt))
            .ToListAsync();

        return ApiResult<IReadOnlyList<InventoryTransactionDto>>.Ok(transactions);
    }

    public async Task<ApiResult<DashboardSummaryDto>> GetSummaryAsync(string companyId)
    {
        if (!ValidationHelper.HasCompanyId(companyId))
        {
            return ApiResult<DashboardSummaryDto>.Fail("CompanyId zorunludur.", "MissingCompanyId");
        }

        var stocks = repository.QueryStocks().Where(x => x.CompanyId == companyId);
        var summary = new DashboardSummaryDto(
            await repository.QueryProducts().CountAsync(x => x.CompanyId == companyId),
            await repository.QueryLocations().CountAsync(x => x.CompanyId == companyId),
            await stocks.CountAsync(),
            await stocks.CountAsync(x => x.Quantity <= x.Product.MinimumStock),
            await stocks.SumAsync(x => (decimal?)x.Quantity) ?? 0);

        return ApiResult<DashboardSummaryDto>.Ok(summary);
    }

    public Task<ApiResult<StockListItemDto>> EntryAsync(MoveStockDto dto) => MoveAsync(dto, TransactionTypes.Entry);

    public Task<ApiResult<StockListItemDto>> ExitAsync(MoveStockDto dto) => MoveAsync(dto, TransactionTypes.Exit);

    private async Task<ApiResult<StockListItemDto>> MoveAsync(MoveStockDto dto, string transactionType)
    {
        if (!ValidationHelper.HasCompanyId(dto.CompanyId))
        {
            return ApiResult<StockListItemDto>.Fail("CompanyId zorunludur.", "MissingCompanyId");
        }

        if (!ValidationHelper.IsValidQuantity(dto.Quantity, dto.Unit))
        {
            return ApiResult<StockListItemDto>.Fail("Adet/miktar yalnızca seçilen birime uygun sayısal değer olmalıdır.");
        }

        var product = await repository.GetProductAsync(dto.ProductId, dto.CompanyId);
        if (product is null)
        {
            return ApiResult<StockListItemDto>.Fail("Ürün bulunamadı veya CompanyId uyuşmuyor.", "Forbidden");
        }

        if (product.Unit != dto.Unit)
        {
            return ApiResult<StockListItemDto>.Fail("Seçilen birim ürün birimiyle uyuşmuyor.");
        }

        var location = await repository.GetLocationAsync(dto.WarehouseLocationId, dto.CompanyId);
        if (location is null)
        {
            return ApiResult<StockListItemDto>.Fail("Lokasyon bulunamadı veya CompanyId uyuşmuyor.", "Forbidden");
        }

        var stock = await repository.GetStockAsync(dto.ProductId, dto.WarehouseLocationId, dto.CompanyId);
        var isNewStock = stock is null;
        if (stock is null)
        {
            if (transactionType == TransactionTypes.Exit)
            {
                return ApiResult<StockListItemDto>.Fail("Bu lokasyonda stok yok.");
            }

            stock = new InventoryStock
            {
                CompanyId = dto.CompanyId,
                ProductId = dto.ProductId,
                WarehouseLocationId = dto.WarehouseLocationId,
                Quantity = 0,
                Unit = dto.Unit
            };
            await repository.AddStockAsync(stock);
        }

        if (stock.Unit != dto.Unit)
        {
            return ApiResult<StockListItemDto>.Fail("Stok birimi işlem birimiyle uyuşmuyor.");
        }

        if (transactionType == TransactionTypes.Exit && stock.Quantity < dto.Quantity)
        {
            return ApiResult<StockListItemDto>.Fail("Yetersiz stok.");
        }

        stock.Quantity = transactionType == TransactionTypes.Entry
            ? stock.Quantity + dto.Quantity
            : stock.Quantity - dto.Quantity;
        stock.UpdatedAt = DateTime.UtcNow;
        if (!isNewStock)
        {
            repository.MarkModified(stock);
        }

        await repository.AddTransactionAsync(new InventoryTransaction
        {
            CompanyId = dto.CompanyId,
            ProductId = dto.ProductId,
            WarehouseLocationId = dto.WarehouseLocationId,
            Quantity = dto.Quantity,
            Unit = dto.Unit,
            TransactionType = transactionType,
            Note = dto.Note?.Trim() ?? string.Empty
        });

        await repository.SaveChangesAsync();

        stock.Product = product;
        stock.WarehouseLocation = location;
        return ApiResult<StockListItemDto>.Ok(ToStockDto(stock), transactionType == TransactionTypes.Entry ? "Stok girişi yapıldı." : "Stok çıkışı yapıldı.");
    }

    private static StockListItemDto ToStockDto(InventoryStock stock) => new(
        stock.Id,
        stock.CompanyId,
        stock.ProductId,
        stock.Product.ProductCode,
        stock.Product.ProductName,
        stock.Product.Category,
        stock.WarehouseLocationId,
        stock.WarehouseLocation.Zone + "-" + stock.WarehouseLocation.Aisle + "-" + stock.WarehouseLocation.Shelf,
        stock.Quantity,
        stock.Unit,
        stock.Product.MinimumStock,
        stock.Quantity <= stock.Product.MinimumStock);
}
