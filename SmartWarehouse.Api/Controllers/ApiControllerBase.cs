using Microsoft.AspNetCore.Mvc;
using SmartWarehouse.Api.Dtos;

namespace SmartWarehouse.Api.Controllers;

[ApiController]
public abstract class ApiControllerBase : ControllerBase
{
    protected IActionResult FromResult<T>(ApiResult<T> result)
    {
        if (result.Success)
        {
            return Ok(result);
        }

        return result.ErrorCode switch
        {
            "MissingCompanyId" => BadRequest(result),
            "Forbidden" => Forbid(),
            "NotFound" => NotFound(result),
            _ => BadRequest(result)
        };
    }
}
