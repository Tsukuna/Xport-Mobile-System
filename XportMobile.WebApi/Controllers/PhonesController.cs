using Microsoft.AspNetCore.Mvc;
using XportMobile.Domain.Features.Phones.Interfaces;
using XportMobile.Domain.Features.Phones.Models;

namespace XportMobile.WebApi.Controllers;

[Route("api/phones")]
public class PhonesController(IPhoneService phoneService) : BaseController
{
    [HttpGet]
    public async Task<IActionResult> GetPhones([FromQuery] bool includeInactive = false, CancellationToken ct = default)
    {
        var result = await phoneService.GetPhonesAsync(includeInactive, ct);
        return Execute(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetPhoneById(int id, CancellationToken ct = default)
    {
        var result = await phoneService.GetPhoneByIdAsync(id, ct);
        return Execute(result);
    }

    [HttpPost]
    public async Task<IActionResult> CreatePhone([FromBody] CreatePhoneRequest request, CancellationToken ct = default)
    {
        var result = await phoneService.CreatePhoneAsync(request, ct);
        return Execute(result);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdatePhone(int id, [FromBody] UpdatePhoneRequest request, CancellationToken ct = default)
    {
        var result = await phoneService.UpdatePhoneAsync(id, request, ct);
        return Execute(result);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeactivatePhone(int id, CancellationToken ct = default)
    {
        var result = await phoneService.DeactivatePhoneAsync(id, ct);
        return Execute(result);
    }
}
