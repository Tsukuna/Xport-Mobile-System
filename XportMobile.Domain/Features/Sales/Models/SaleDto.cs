namespace XportMobile.Domain.Features.Sales.Models;

public record SaleDto(
    int Id,
    int PhoneId,
    string PhoneName,
    int Quantity,
    decimal UnitCostPrice,
    decimal UnitSoldPrice,
    decimal TotalAmount,
    decimal Profit,
    DateTime SaleDate,
    string? CustomerName,
    string? Note,
    DateTime CreatedAt);
