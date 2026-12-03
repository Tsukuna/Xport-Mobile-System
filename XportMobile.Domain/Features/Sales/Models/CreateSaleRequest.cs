namespace XportMobile.Domain.Features.Sales.Models;

public record CreateSaleRequest(
    int PhoneId,
    int Quantity,
    decimal UnitSoldPrice,
    DateTime? SaleDate = null,
    string? CustomerName = null,
    string? Note = null);
