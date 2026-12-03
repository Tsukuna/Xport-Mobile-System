using Microsoft.EntityFrameworkCore;
using XportMobile.Database.Entities;

namespace XportMobile.Database;

public static class DbSeeder
{
    public static async Task InitializeAsync(AppDbContext db, CancellationToken ct = default)
    {
        await db.Database.MigrateAsync(ct);

        if (await db.Phones.AnyAsync(ct))
        {
            return;
        }

        var createdAt = DateTime.UtcNow.AddDays(-30);

        var phones = new List<Phone>
        {
            new() { Brand = "Apple", Model = "iPhone 16 Pro", Storage = "256GB", Color = "Natural Titanium", CostPrice = 980m, SellingPrice = 1149m, StockQuantity = 12, IsActive = true, CreatedAt = createdAt },
            new() { Brand = "Apple", Model = "iPhone 16", Storage = "128GB", Color = "Ultramarine", CostPrice = 710m, SellingPrice = 849m, StockQuantity = 18, IsActive = true, CreatedAt = createdAt },
            new() { Brand = "Samsung", Model = "Galaxy S25 Ultra", Storage = "512GB", Color = "Titanium Black", CostPrice = 1050m, SellingPrice = 1299m, StockQuantity = 9, IsActive = false, CreatedAt = createdAt },
            new() { Brand = "Samsung", Model = "Galaxy A55", Storage = "256GB", Color = "Awesome Iceblue", CostPrice = 310m, SellingPrice = 399m, StockQuantity = 25, IsActive = true, CreatedAt = createdAt },
            new() { Brand = "Xiaomi", Model = "14T Pro", Storage = "512GB", Color = "Titan Gray", CostPrice = 540m, SellingPrice = 679m, StockQuantity = 14, IsActive = true, CreatedAt = createdAt },
            new() { Brand = "Google", Model = "Pixel 9", Storage = "128GB", Color = "Obsidian", CostPrice = 640m, SellingPrice = 799m, StockQuantity = 10, IsActive = true, CreatedAt = createdAt },
            new() { Brand = "Vivo", Model = "V40", Storage = "256GB", Color = "Ganges Blue", CostPrice = 360m, SellingPrice = 459m, StockQuantity = 16, IsActive = true, CreatedAt = createdAt },
            new() { Brand = "Oppo", Model = "Reno 12", Storage = "256GB", Color = "Astro Silver", CostPrice = 340m, SellingPrice = 429m, StockQuantity = 20, IsActive = false, CreatedAt = createdAt }
        };

        db.Phones.AddRange(phones);
        await db.SaveChangesAsync(ct);

        var today = DateTime.Today;

        var sales = new List<Sale>
        {
            // Earlier month sales
            new() { PhoneId = phones[3].Id, Quantity = 2, UnitSoldPrice = 399m, SaleDate = today.AddDays(-20).AddHours(11), CustomerName = "Ko Aung", Note = "Family bundle", CreatedAt = today.AddDays(-20) },
            new() { PhoneId = phones[1].Id, Quantity = 1, UnitSoldPrice = 849m, SaleDate = today.AddDays(-12).AddHours(15), CustomerName = "Ma Su", Note = null, CreatedAt = today.AddDays(-12) },

            // Earlier this week sales
            new() { PhoneId = phones[4].Id, Quantity = 1, UnitSoldPrice = 669m, SaleDate = today.AddDays(-4).AddHours(10), CustomerName = "U Kyaw", Note = "$10 promo discount", CreatedAt = today.AddDays(-4) },
            new() { PhoneId = phones[0].Id, Quantity = 1, UnitSoldPrice = 1149m, SaleDate = today.AddDays(-2).AddHours(13), CustomerName = "Ma Hnin", Note = "With clear case", CreatedAt = today.AddDays(-2) },
            new() { PhoneId = phones[6].Id, Quantity = 2, UnitSoldPrice = 455m, SaleDate = today.AddDays(-2).AddHours(17), CustomerName = "Ko Zaw", Note = null, CreatedAt = today.AddDays(-2) },
            new() { PhoneId = phones[2].Id, Quantity = 1, UnitSoldPrice = 1280m, SaleDate = today.AddDays(-1).AddHours(12), CustomerName = "Daw Mya", Note = "VIP customer", CreatedAt = today.AddDays(-1) },
            new() { PhoneId = phones[5].Id, Quantity = 1, UnitSoldPrice = 799m, SaleDate = today.AddDays(-1).AddHours(16), CustomerName = "Ko Min", Note = null, CreatedAt = today.AddDays(-1) },

            // Today's sales
            new() { PhoneId = phones[0].Id, Quantity = 1, UnitSoldPrice = 1149m, SaleDate = today.AddHours(9).AddMinutes(30), CustomerName = "Ko Thura", Note = "Morning walk-in", CreatedAt = today.AddHours(9).AddMinutes(30) },
            new() { PhoneId = phones[3].Id, Quantity = 3, UnitSoldPrice = 390m, SaleDate = today.AddHours(11).AddMinutes(15), CustomerName = "ABC Logistics", Note = "Staff phones", CreatedAt = today.AddHours(11).AddMinutes(15) },
            new() { PhoneId = phones[1].Id, Quantity = 1, UnitSoldPrice = 849m, SaleDate = today.AddHours(14), CustomerName = "Ma Phyu", Note = null, CreatedAt = today.AddHours(14) },
            new() { PhoneId = phones[7].Id, Quantity = 2, UnitSoldPrice = 429m, SaleDate = today.AddHours(16).AddMinutes(45), CustomerName = "Ko Nyein", Note = "Cash payment", CreatedAt = today.AddHours(16).AddMinutes(45) }
        };

        db.Sales.AddRange(sales);
        await db.SaveChangesAsync(ct);
    }
}
