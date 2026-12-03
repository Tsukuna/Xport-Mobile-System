namespace XportMobile.Domain.Features.Phones.Models;

public record UpdatePhoneRequest
(
    string Brand,
    string Model,
    string Storage,
    string Color,
    decimal CostPrice,
    decimal SellingPrice,
    int StockQuantity,
    bool IsActive = true
    
);
