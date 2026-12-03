using ClosedXML.Excel;
using Microsoft.Extensions.Hosting;
using XportMobile.Database.Entities;
using XportMobile.Domain.Features.Reports.Interfaces;
using XportMobile.Domain.Features.Reports.Models;

namespace XportMobile.Domain.Features.Reports.Services;

public class ExcelService : IExcelService
{
    private const string CurrencyFormat = "$#,##0.00";
    private const string IntegerFormat = "#,##0";
    private const string DateFormat = "yyyy-mm-dd hh:mm";

    private readonly IHostEnvironment _env;

    public ExcelService(IHostEnvironment env)
    {
        _env = env;
    }

    public ReportFileDto BuildSalesReport(string reportTitle, string sheetName, string fileName, List<Sale> sales)
    {
        using var workbook = new XLWorkbook();
        var ws = workbook.Worksheets.Add(sheetName);
        ws.Style.Font.FontName = "Calibri";
        ws.Style.Font.FontSize = 11;

        ws.Cell(1, 1).Value = reportTitle;
        var titleRange = ws.Range(1, 1, 1, 6).Merge();
        titleRange.Style.Font.Bold = true;
        titleRange.Style.Font.FontSize = 15;
        titleRange.Style.Font.FontColor = XLColor.White;
        titleRange.Style.Fill.BackgroundColor = XLColor.FromHtml("#1F4E78");
        titleRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
        titleRange.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
        ws.Row(1).Height = 28;

        ws.Cell(2, 1).Value = $"Generated: {DateTime.Now:yyyy-MM-dd HH:mm}";
        var subtitleRange = ws.Range(2, 1, 2, 6).Merge();
        subtitleRange.Style.Font.Italic = true;
        subtitleRange.Style.Font.FontSize = 10;
        subtitleRange.Style.Font.FontColor = XLColor.FromHtml("#595959");
        subtitleRange.Style.Fill.BackgroundColor = XLColor.FromHtml("#D9E1F2");

        const int headerRow = 4;
        string[] headers = ["Sale Date", "Phone", "Quantity", "Unit Price", "Total Amount", "Profit"];
        for (var col = 1; col <= headers.Length; col++)
        {
            ws.Cell(headerRow, col).Value = headers[col - 1];
        }

        var headerRange = ws.Range(headerRow, 1, headerRow, 6);
        headerRange.Style.Font.Bold = true;
        headerRange.Style.Font.FontColor = XLColor.White;
        headerRange.Style.Fill.BackgroundColor = XLColor.FromHtml("#2F5597");
        headerRange.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
        ws.Row(headerRow).Height = 22;

        if (sales.Count == 0)
        {
            const int emptyRow = headerRow + 1;
            ws.Cell(emptyRow, 1).Value = "No sales recorded for the selected period.";
            var emptyRange = ws.Range(emptyRow, 1, emptyRow, 6).Merge();
            emptyRange.Style.Font.Italic = true;
            emptyRange.Style.Font.FontColor = XLColor.FromHtml("#595959");
            emptyRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            emptyRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            ws.Row(emptyRow).Height = 24;

            ws.Columns(1, 6).AdjustToContents(headerRow, headerRow, 14, 45);
            return SaveReport(workbook, fileName);
        }

        const int firstDataRow = headerRow + 1;
        for (var i = 0; i < sales.Count; i++)
        {
            var row = firstDataRow + i;
            var sale = sales[i];
            var profit = (sale.UnitSoldPrice - sale.Phone.CostPrice) * sale.Quantity;

            ws.Cell(row, 1).Value = sale.SaleDate;
            ws.Cell(row, 1).Style.DateFormat.Format = DateFormat;
            ws.Cell(row, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            ws.Cell(row, 2).Value = $"{sale.Phone.Brand} {sale.Phone.Model} ({sale.Phone.Storage}, {sale.Phone.Color})";

            ws.Cell(row, 3).Value = sale.Quantity;
            ws.Cell(row, 3).Style.NumberFormat.Format = IntegerFormat;
            ws.Cell(row, 3).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            ws.Cell(row, 4).Value = sale.UnitSoldPrice;
            ws.Cell(row, 4).Style.NumberFormat.Format = CurrencyFormat;

            ws.Cell(row, 5).FormulaA1 = $"C{row}*D{row}";
            ws.Cell(row, 5).Style.NumberFormat.Format = CurrencyFormat;

            ws.Cell(row, 6).Value = profit;
            ws.Cell(row, 6).Style.NumberFormat.Format = CurrencyFormat;
        }

        var lastDataRow = firstDataRow + sales.Count - 1;

        var tableRange = ws.Range(headerRow, 1, lastDataRow, 6);
        var table = tableRange.CreateTable("SalesTable");
        table.Theme = XLTableTheme.TableStyleMedium2;
        table.ShowAutoFilter = true;

        var totalsRow = lastDataRow + 1;
        ws.Cell(totalsRow, 1).Value = "TOTAL";
        ws.Range(totalsRow, 1, totalsRow, 2).Merge();

        ws.Cell(totalsRow, 3).FormulaA1 = $"SUM(C{firstDataRow}:C{lastDataRow})";
        ws.Cell(totalsRow, 3).Style.NumberFormat.Format = IntegerFormat;
        ws.Cell(totalsRow, 3).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

        ws.Cell(totalsRow, 5).FormulaA1 = $"SUM(E{firstDataRow}:E{lastDataRow})";
        ws.Cell(totalsRow, 5).Style.NumberFormat.Format = CurrencyFormat;

        ws.Cell(totalsRow, 6).FormulaA1 = $"SUM(F{firstDataRow}:F{lastDataRow})";
        ws.Cell(totalsRow, 6).Style.NumberFormat.Format = CurrencyFormat;

        var totalsRange = ws.Range(totalsRow, 1, totalsRow, 6);
        totalsRange.Style.Font.Bold = true;
        totalsRange.Style.Fill.BackgroundColor = XLColor.FromHtml("#D9E1F2");
        totalsRange.Style.Border.TopBorder = XLBorderStyleValues.Thin;
        totalsRange.Style.Border.BottomBorder = XLBorderStyleValues.Double;
        ws.Row(totalsRow).Height = 22;

        var countRow = totalsRow + 1;
        ws.Cell(countRow, 1).Value = "Transactions Count";
        ws.Range(countRow, 1, countRow, 2).Merge();
        ws.Cell(countRow, 3).FormulaA1 = $"COUNT(C{firstDataRow}:C{lastDataRow})";
        ws.Cell(countRow, 3).Style.NumberFormat.Format = IntegerFormat;
        ws.Cell(countRow, 3).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        ws.Range(countRow, 1, countRow, 3).Style.Font.Bold = true;

        // Exclude merged title rows 1-2 so banner text does not stretch column A
        ws.Columns(1, 6).AdjustToContents(headerRow, countRow, 14, 50);

        return SaveReport(workbook, fileName);
    }

    private ReportFileDto SaveReport(XLWorkbook workbook, string fileName)
    {
        var reportsDirectory = Path.Combine(_env.ContentRootPath, "Reports");
        Directory.CreateDirectory(reportsDirectory);
        var savedFilePath = Path.Combine(reportsDirectory, fileName);

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        var bytes = stream.ToArray();

        File.WriteAllBytes(savedFilePath, bytes);
        return new ReportFileDto(bytes, fileName, savedFilePath);
    }
}
