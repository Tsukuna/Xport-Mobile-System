using System.Globalization;
using Microsoft.EntityFrameworkCore;
using XportMobile.Database;
using XportMobile.Database.Entities;
using XportMobile.Domain.Features.Reports.Interfaces;
using XportMobile.Domain.Features.Reports.Models;
using XportMobile.Shared;

namespace XportMobile.Domain.Features.Reports.Services;

public class ReportService : IReportService
{
    private readonly AppDbContext _db;
    private readonly IExcelService _excelService;

    public ReportService(AppDbContext db, IExcelService excelService)
    {
        _db = db;
        _excelService = excelService;
    }

    public async Task<Result<ReportFileDto>> GenerateDailyReportAsync(DailyReportRequest request, CancellationToken ct = default)
    {
        var start = request.Date.ToDateTime(TimeOnly.MinValue);
        var endExclusive = start.AddDays(1);

        var sales = await QuerySalesInRangeAsync(start, endExclusive, ct);
        var title = $"Daily Sales Report - {request.Date:yyyy-MM-dd}";
        var fileName = $"DailySalesReport_{request.Date:yyyy-MM-dd}.xlsx";

        var report = _excelService.BuildSalesReport(title, "Daily Sales", fileName, sales);
        return Result<ReportFileDto>.Success(report);
    }

    public async Task<Result<ReportFileDto>> GenerateWeeklyReportAsync(WeeklyReportRequest request, CancellationToken ct = default)
    {
        var endDate = request.StartDate.AddDays(6);
        var start = request.StartDate.ToDateTime(TimeOnly.MinValue);
        var endExclusive = endDate.AddDays(1).ToDateTime(TimeOnly.MinValue);

        var sales = await QuerySalesInRangeAsync(start, endExclusive, ct);
        var title = $"Weekly Sales Report - {request.StartDate:yyyy-MM-dd} to {endDate:yyyy-MM-dd}";
        var fileName = $"WeeklySalesReport_{request.StartDate:yyyy-MM-dd}_to_{endDate:yyyy-MM-dd}.xlsx";

        var report = _excelService.BuildSalesReport(title, "Weekly Sales", fileName, sales);
        return Result<ReportFileDto>.Success(report);
    }

    public async Task<Result<ReportFileDto>> GenerateMonthlyReportAsync(MonthlyReportRequest request, CancellationToken ct = default)
    {
        if (request.Month is < 1 or > 12)
        {
            return Result<ReportFileDto>.ValidationError("Month must be between 1 and 12.");
        }

        if (request.Year is < 2000 or > 2100)
        {
            return Result<ReportFileDto>.ValidationError("Year must be between 2000 and 2100.");
        }

        var start = new DateTime(request.Year, request.Month, 1);
        var endExclusive = start.AddMonths(1);

        var sales = await QuerySalesInRangeAsync(start, endExclusive, ct);
        var monthLabel = start.ToString("MMMM yyyy", CultureInfo.InvariantCulture);
        var title = $"Monthly Sales Report - {monthLabel}";
        var fileName = $"MonthlySalesReport_{request.Year:D4}-{request.Month:D2}.xlsx";

        var report = _excelService.BuildSalesReport(title, "Monthly Sales", fileName, sales);
        return Result<ReportFileDto>.Success(report);
    }

    private async Task<List<Sale>> QuerySalesInRangeAsync(DateTime startInclusive, DateTime endExclusive, CancellationToken ct)
    {
        return await _db.Sales
            .AsNoTracking()
            .Include(s => s.Phone)
            .Where(s => s.SaleDate >= startInclusive && s.SaleDate < endExclusive)
            .OrderBy(s => s.SaleDate)
            .ThenBy(s => s.Id)
            .ToListAsync(ct);
    }
}
