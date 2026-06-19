using Microsoft.AspNetCore.Mvc;
using SmartWarehouse.Api.Dtos;
using SmartWarehouse.Api.Managers;

namespace SmartWarehouse.Api.Controllers;

[Route("api/locations")]
public class LocationsController(ILocationManager manager) : ApiControllerBase
{
    [HttpGet("by-company/{companyId}")]
    public async Task<IActionResult> GetByCompany(string companyId)
    {
        return FromResult(await manager.GetByCompanyAsync(companyId));
    }

    [HttpPost("create")]
    public async Task<IActionResult> Create([FromBody] CreateLocationDto dto)
    {
        return FromResult(await manager.CreateAsync(dto));
    }

    [HttpPost("update")]
    public async Task<IActionResult> Update([FromBody] UpdateLocationDto dto)
    {
        return FromResult(await manager.UpdateAsync(dto));
    }

    [HttpPost("delete")]
    public async Task<IActionResult> Delete([FromBody] DeleteDto dto)
    {
        return FromResult(await manager.DeleteAsync(dto));
    }
}
