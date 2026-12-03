using XportMobile.Domain.Features.Sales.Models;
using XportMobile.Shared;

namespace XportMobile.Domain.Features.Sales.Interfaces;

public interface ISalesService
{
    Task<Result<List<SaleDto>>> GetSalesAsync(CancellationToken ct = default);
    Task<Result<SaleDto>> CreateSaleAsync(CreateSaleRequest request, CancellationToken ct = default);
}
