using Microsoft.AspNetCore.Mvc;
using XportMobile.Shared;

namespace XportMobile.WebApi.Controllers;

[ApiController]
public abstract class BaseController : ControllerBase
{
    protected IActionResult Execute<T>(Result<T> result)
    {
        if (result.IsValidationError()) return BadRequest(result);
        if (result.IsNotFound()) return NotFound(result);
        if (result.IsSystemError()) return StatusCode(StatusCodes.Status500InternalServerError, result);
        return Ok(result);
    }
}
