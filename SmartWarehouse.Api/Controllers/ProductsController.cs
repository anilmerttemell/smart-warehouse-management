using Microsoft.AspNetCore.Mvc;
using SmartWarehouse.Api.Dtos;
using SmartWarehouse.Api.Managers;

namespace SmartWarehouse.Api.Controllers;

[Route("api/products")]
public class ProductsController(IProductManager manager) : ApiControllerBase
{
    [HttpGet("paged")]
    public async Task<IActionResult> GetPaged(
        [FromQuery] string companyId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 25,
        [FromQuery] string? search = null,
        [FromQuery] string? category = null)
    {
        return FromResult(await manager.GetPagedAsync(companyId, page, pageSize, search, category));
    }

    [HttpGet("by-company/{companyId}")]
    public async Task<IActionResult> GetByCompany(string companyId)
    {
        return FromResult(await manager.GetByCompanyAsync(companyId));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, [FromQuery] string companyId)
    {
        return FromResult(await manager.GetByIdAsync(id, companyId));
    }

    [HttpPost("create")]
    public async Task<IActionResult> Create([FromBody] CreateProductDto dto)
    {
        return FromResult(await manager.CreateAsync(dto));
    }

    [HttpPost("update")]
    public async Task<IActionResult> Update([FromBody] UpdateProductDto dto)
    {
        return FromResult(await manager.UpdateAsync(dto));
    }

    [HttpPost("delete")]
    public async Task<IActionResult> Delete([FromBody] DeleteDto dto)
    {
        return FromResult(await manager.DeleteAsync(dto));
    }
}
