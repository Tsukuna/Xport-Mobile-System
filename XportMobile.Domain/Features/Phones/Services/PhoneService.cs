using Microsoft.EntityFrameworkCore;
using XportMobile.Database;
using XportMobile.Database.Entities;
using XportMobile.Domain.Features.Phones.Interfaces;
using XportMobile.Domain.Features.Phones.Models;
using XportMobile.Shared;

namespace XportMobile.Domain.Features.Phones.Services;

public class PhoneService : IPhoneService
{
    private readonly AppDbContext _db;

    public PhoneService(AppDbContext db)
    {
        _db = db;
    }
    public async Task<Result<List<PhoneDto>>> GetPhonesAsync(bool includeInactive = false, CancellationToken ct = default)
    {
        var query = _db.Phones.AsNoTracking();
        if (!includeInactive)
        {
            query = query.Where(p => p.IsActive);
        }

        var phones = await query
            .OrderBy(p => p.Brand) // sort by brand first
            .ThenBy(p => p.Model) // then by model
            .Select(p => MapToDto(p))
            .ToListAsync(ct);

        return Result<List<PhoneDto>>.Success(phones);
    }

    public async Task<Result<PhoneDto>> GetPhoneByIdAsync(int id, CancellationToken ct = default)
    {
        var phone = await _db.Phones.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id, ct);
        if (phone is null)
        {
            return Result<PhoneDto>.NotFound($"Phone with ID {id} was not found.");
        }

        return Result<PhoneDto>.Success(MapToDto(phone));
    }

    public async Task<Result<PhoneDto>> CreatePhoneAsync(CreatePhoneRequest request, CancellationToken ct = default)
    {
        var validationError = ValidateFields(request.Brand, request.Model, request.Storage, request.Color, request.CostPrice, request.SellingPrice, request.StockQuantity);
        if (validationError is not null)
        {
            return Result<PhoneDto>.ValidationError(validationError);
        }

        var phone = new Phone
        {
            Brand = request.Brand.Trim(),
            Model = request.Model.Trim(),
            Storage = request.Storage.Trim(),
            Color = request.Color.Trim(),
            CostPrice = request.CostPrice,
            SellingPrice = request.SellingPrice,
            StockQuantity = request.StockQuantity,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _db.Phones.Add(phone);
        await _db.SaveChangesAsync(ct);

        return Result<PhoneDto>.Success(MapToDto(phone), "Phone created successfully.");
    }

    public async Task<Result<PhoneDto>> UpdatePhoneAsync(int id, UpdatePhoneRequest request, CancellationToken ct = default)
    {
        var validationError = ValidateFields(request.Brand, request.Model, request.Storage, request.Color, request.CostPrice, request.SellingPrice, request.StockQuantity);
        if (validationError is not null)
        {
            return Result<PhoneDto>.ValidationError(validationError);
        }

        var phone = await _db.Phones.FirstOrDefaultAsync(p => p.Id == id, ct);
        if (phone is null)
        {
            return Result<PhoneDto>.NotFound($"Phone with ID {id} was not found.");
        }

        phone.Brand = request.Brand.Trim();
        phone.Model = request.Model.Trim();
        phone.Storage = request.Storage.Trim();
        phone.Color = request.Color.Trim();
        phone.CostPrice = request.CostPrice;
        phone.SellingPrice = request.SellingPrice;
        phone.StockQuantity = request.StockQuantity;
        phone.IsActive = request.IsActive;

        await _db.SaveChangesAsync(ct);

        return Result<PhoneDto>.Success(MapToDto(phone), "Phone updated successfully.");
    }

    public async Task<Result<bool>> DeactivatePhoneAsync(int id, CancellationToken ct = default)
    {
        var phone = await _db.Phones.FirstOrDefaultAsync(p => p.Id == id, ct);
        if (phone is null)
        {
            return Result<bool>.NotFound($"Phone with ID {id} was not found.");
        }

        phone.IsActive = false;
        await _db.SaveChangesAsync(ct);

        return Result<bool>.DeleteSuccess("Phone deactivated successfully.");
    }

    private static string? ValidateFields(string brand, string model, string storage, string color, decimal costPrice, decimal sellingPrice, int stockQuantity)
    {
        if (string.IsNullOrWhiteSpace(brand)) return "Brand is required.";
        if (string.IsNullOrWhiteSpace(model)) return "Model is required.";
        if (string.IsNullOrWhiteSpace(storage)) return "Storage is required.";
        if (string.IsNullOrWhiteSpace(color)) return "Color is required.";
        if (costPrice < 0) return "Cost price cannot be negative.";
        if (sellingPrice < 0) return "Selling price cannot be negative.";
        if (stockQuantity < 0) return "Stock quantity cannot be negative.";
        return null;
    }

    private static PhoneDto MapToDto(Phone p) => new(
        p.Id,
        p.Brand,
        p.Model,
        p.Storage,
        p.Color,
        p.CostPrice,
        p.SellingPrice,
        p.StockQuantity,
        p.IsActive,
        p.CreatedAt);
}
