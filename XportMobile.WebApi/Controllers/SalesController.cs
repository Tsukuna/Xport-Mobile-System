using Microsoft.AspNetCore.Mvc;
using XportMobile.Domain.Features.Sales.Interfaces;
using XportMobile.Domain.Features.Sales.Models;

namespace XportMobile.WebApi.Controllers;

[Route("api/sales")]
public class SalesController(ISalesService salesService) : BaseController
{
    [HttpGet]
    public async Task<IActionResult> GetSales(CancellationToken ct = default)
    {
        var result = await salesService.GetSalesAsync(ct);
        return Execute(result);
    }

    [HttpPost]
    public async Task<IActionResult> CreateSale([FromBody] CreateSaleRequest request, CancellationToken ct = default)
    {
        var result = await salesService.CreateSaleAsync(request, ct);
        return Execute(result);
    }
}
