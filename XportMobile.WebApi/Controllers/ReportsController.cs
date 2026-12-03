using Microsoft.AspNetCore.Mvc;
using XportMobile.Domain.Features.Reports.Interfaces;
using XportMobile.Domain.Features.Reports.Models;
using XportMobile.Shared;

namespace XportMobile.WebApi.Controllers;

[Route("api/reports")]
public class ReportsController(IReportService reportService) : BaseController
{
    private const string ExcelContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

    [HttpGet("daily")]
    public async Task<IActionResult> DownloadDailyReport([FromQuery] DateOnly? date = null, CancellationToken ct = default)
    {
        var targetDate = date ?? DateOnly.FromDateTime(DateTime.Today);
        var result = await reportService.GenerateDailyReportAsync(new DailyReportRequest(targetDate), ct);
        return ToExcelResult(result);
    }

    [HttpGet("weekly")]
    public async Task<IActionResult> DownloadWeeklyReport([FromQuery] DateOnly? startDate = null, CancellationToken ct = default)
    {
        var targetStart = startDate ?? DateOnly.FromDateTime(DateTime.Today.AddDays(-6));
        var result = await reportService.GenerateWeeklyReportAsync(new WeeklyReportRequest(targetStart), ct);
        return ToExcelResult(result);
    }

    [HttpGet("monthly")]
    public async Task<IActionResult> DownloadMonthlyReport(
        [FromQuery] int? year = null,
        [FromQuery] int? month = null,
        CancellationToken ct = default)
    {
        var today = DateTime.Today;
        var result = await reportService.GenerateMonthlyReportAsync(
            new MonthlyReportRequest(year ?? today.Year, month ?? today.Month),
            ct);
        return ToExcelResult(result);
    }

    private IActionResult ToExcelResult(Result<ReportFileDto> result)
    {
        if (result.IsError || result.Data is null)
        {
            return Execute(result);
        }

        return File(result.Data.Content, ExcelContentType, result.Data.FileName);
    }
}
