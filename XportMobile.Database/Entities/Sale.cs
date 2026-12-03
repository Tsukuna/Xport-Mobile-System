namespace XportMobile.Database.Entities;

public class Sale
{
    public int Id { get; set; }
    public int PhoneId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitSoldPrice { get; set; }
    public DateTime SaleDate { get; set; }
    public string? CustomerName { get; set; }
    public string? Note { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Phone Phone { get; set; } = null!;
}
