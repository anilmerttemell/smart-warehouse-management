using SmartWarehouse.Api.Dtos;

namespace SmartWarehouse.Api.Managers;

public interface IInventoryManager
{
    Task<ApiResult<PagedResult<StockListItemDto>>> GetPagedStocksAsync(string companyId, int page, int pageSize, string? search, string? unit);
    Task<ApiResult<IReadOnlyList<InventoryTransactionDto>>> GetRecentTransactionsAsync(string companyId);
    Task<ApiResult<DashboardSummaryDto>> GetSummaryAsync(string companyId);
    Task<ApiResult<StockListItemDto>> EntryAsync(MoveStockDto dto);
    Task<ApiResult<StockListItemDto>> ExitAsync(MoveStockDto dto);
}
