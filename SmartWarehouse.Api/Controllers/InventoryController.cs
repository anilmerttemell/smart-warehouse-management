using Microsoft.AspNetCore.Mvc;
using SmartWarehouse.Api.Dtos;
using SmartWarehouse.Api.Managers;

namespace SmartWarehouse.Api.Controllers;

[Route("api/inventory")]
public class InventoryController(IInventoryManager manager) : ApiControllerBase
{
    [HttpGet("stocks")]
    public async Task<IActionResult> GetStocks(
        [FromQuery] string companyId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 25,
        [FromQuery] string? search = null,
        [FromQuery] string? unit = null)
    {
        return FromResult(await manager.GetPagedStocksAsync(companyId, page, pageSize, search, unit));
    }

    [HttpGet("transactions/recent")]
    public async Task<IActionResult> GetRecentTransactions([FromQuery] string companyId)
    {
        return FromResult(await manager.GetRecentTransactionsAsync(companyId));
    }

    [HttpGet("summary")]
    public async Task<IActionResult> GetSummary([FromQuery] string companyId)
    {
        return FromResult(await manager.GetSummaryAsync(companyId));
    }

    [HttpPost("entry")]
    public async Task<IActionResult> Entry([FromBody] MoveStockDto dto)
    {
        return FromResult(await manager.EntryAsync(dto));
    }

    [HttpPost("exit")]
    public async Task<IActionResult> Exit([FromBody] MoveStockDto dto)
    {
        return FromResult(await manager.ExitAsync(dto));
    }
}
