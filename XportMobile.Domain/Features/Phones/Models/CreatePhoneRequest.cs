namespace XportMobile.Domain.Features.Phones.Models;

public record CreatePhoneRequest(
    string Brand,
    string Model,
    string Storage,
    string Color,
    decimal CostPrice,
    decimal SellingPrice,
    int StockQuantity);
