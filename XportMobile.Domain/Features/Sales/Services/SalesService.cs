using Microsoft.EntityFrameworkCore;
using XportMobile.Database;
using XportMobile.Database.Entities;
using XportMobile.Domain.Features.Sales.Interfaces;
using XportMobile.Domain.Features.Sales.Models;
using XportMobile.Shared;

namespace XportMobile.Domain.Features.Sales.Services;

public class SalesService : ISalesService
{
    private readonly AppDbContext _db;
    public SalesService(AppDbContext db)
    {
        _db = db;
    }
    public async Task<Result<List<SaleDto>>> GetSalesAsync(CancellationToken ct = default)
    {
        var sales = await _db.Sales
            .AsNoTracking()
            .Include(s => s.Phone)
            .OrderByDescending(s => s.SaleDate)
            .ThenByDescending(s => s.Id)
            .Select(s => new SaleDto(
                s.Id,
                s.PhoneId,
                $"{s.Phone.Brand} {s.Phone.Model} ({s.Phone.Storage}, {s.Phone.Color})",
                s.Quantity,
                s.Phone.CostPrice,
                s.UnitSoldPrice,
                s.UnitSoldPrice * s.Quantity,
                (s.UnitSoldPrice - s.Phone.CostPrice) * s.Quantity,
                s.SaleDate,
                s.CustomerName,
                s.Note,
                s.CreatedAt))
            .ToListAsync(ct);

        return Result<List<SaleDto>>.Success(sales);
    }

    public async Task<Result<SaleDto>> CreateSaleAsync(CreateSaleRequest request, CancellationToken ct = default)
    {
        if (request.Quantity <= 0)
        {
            return Result<SaleDto>.ValidationError("Quantity must be greater than zero.");
        }

        if (request.UnitSoldPrice < 0)
        {
            return Result<SaleDto>.ValidationError("Unit sold price cannot be negative.");
        }

        var phone = await _db.Phones.FirstOrDefaultAsync(p => p.Id == request.PhoneId, ct);
        if (phone is null)
        {
            return Result<SaleDto>.NotFound($"Phone with ID {request.PhoneId} was not found.");
        }   

        if (!phone.IsActive)
        {
            return Result<SaleDto>.ValidationError($"Phone '{phone.Brand} {phone.Model}' is inactive and cannot be sold.");
        }

        if (phone.StockQuantity < request.Quantity)
        {
            return Result<SaleDto>.ValidationError(
                $"Insufficient stock for '{phone.Brand} {phone.Model}'. Available: {phone.StockQuantity}, requested: {request.Quantity}.");
        }

        phone.StockQuantity -= request.Quantity;

        var sale = new Sale
        {
            PhoneId = phone.Id,
            Quantity = request.Quantity,
            UnitSoldPrice = request.UnitSoldPrice,
            SaleDate = request.SaleDate ?? DateTime.Now,
            CustomerName = string.IsNullOrWhiteSpace(request.CustomerName) ? null : request.CustomerName.Trim(),
            Note = string.IsNullOrWhiteSpace(request.Note) ? null : request.Note.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        _db.Sales.Add(sale);
        await _db.SaveChangesAsync(ct);

        var dto = new SaleDto(
            sale.Id,
            phone.Id,
            $"{phone.Brand} {phone.Model} ({phone.Storage}, {phone.Color})",
            sale.Quantity,
            phone.CostPrice,
            sale.UnitSoldPrice,
            sale.UnitSoldPrice * sale.Quantity,
            (sale.UnitSoldPrice - phone.CostPrice) * sale.Quantity,
            sale.SaleDate,
            sale.CustomerName,
            sale.Note,
            sale.CreatedAt);

        return Result<SaleDto>.Success(dto, "Sale recorded successfully.");
    }
}
