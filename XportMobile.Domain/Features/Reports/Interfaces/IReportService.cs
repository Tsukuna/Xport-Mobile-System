using XportMobile.Domain.Features.Reports.Models;
using XportMobile.Shared;

namespace XportMobile.Domain.Features.Reports.Interfaces;

public interface IReportService
{
    Task<Result<ReportFileDto>> GenerateDailyReportAsync(DailyReportRequest request, CancellationToken ct = default);
    Task<Result<ReportFileDto>> GenerateWeeklyReportAsync(WeeklyReportRequest request, CancellationToken ct = default);
    Task<Result<ReportFileDto>> GenerateMonthlyReportAsync(MonthlyReportRequest request, CancellationToken ct = default);
}
