using XportMobile.Database.Entities;
using XportMobile.Domain.Features.Reports.Models;

namespace XportMobile.Domain.Features.Reports.Interfaces;

public interface IExcelService
{
    ReportFileDto BuildSalesReport(string reportTitle, string sheetName, string fileName, List<Sale> sales);
}
