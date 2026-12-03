namespace XportMobile.Domain.Features.Phones.Models;

public record PhoneDto(
    int Id,
    string Brand,
    string Model,
    string Storage,
    string Color,
    decimal CostPrice,
    decimal SellingPrice,
    int StockQuantity,
    bool IsActive,
    DateTime CreatedAt);
