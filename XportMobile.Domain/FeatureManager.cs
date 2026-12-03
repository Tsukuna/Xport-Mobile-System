using Microsoft.AspNetCore.Builder;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using XportMobile.Database;
using XportMobile.Domain.Features.Phones.Interfaces;
using XportMobile.Domain.Features.Phones.Services;
using XportMobile.Domain.Features.Reports.Interfaces;
using XportMobile.Domain.Features.Reports.Services;
using XportMobile.Domain.Features.Sales.Interfaces;
using XportMobile.Domain.Features.Sales.Services;

namespace XportMobile.Domain;

public static class FeatureManager
{
    public static WebApplicationBuilder AddDomain(this WebApplicationBuilder builder)
    {
        // 1. Database (SQLite)
        var rawConnectionString = builder.Configuration.GetConnectionString("DefaultConnection")
            ?? "Data Source=Data/MobileSales.db";

        // 2.Convert the relative path to an absolute path if necessary
        var sqliteBuilder = new SqliteConnectionStringBuilder(rawConnectionString);
        if (!string.IsNullOrWhiteSpace(sqliteBuilder.DataSource)
            && !Path.IsPathRooted(sqliteBuilder.DataSource)
            && sqliteBuilder.DataSource != ":memory:")
        {
            sqliteBuilder.DataSource = Path.GetFullPath(
                Path.Combine(builder.Environment.ContentRootPath, sqliteBuilder.DataSource));
        }

        // 3. Ensure the directory for the database file exists
        var dbDirectory = Path.GetDirectoryName(sqliteBuilder.DataSource);
        if (!string.IsNullOrEmpty(dbDirectory))
        {
            Directory.CreateDirectory(dbDirectory);
        }

        builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseSqlite(sqliteBuilder.ToString()));

        // 4. Feature Services (direct DI registration)
        builder.Services.AddScoped<IPhoneService, PhoneService>();
        builder.Services.AddScoped<ISalesService, SalesService>();
        builder.Services.AddScoped<IExcelService, ExcelService>();
        builder.Services.AddScoped<IReportService, ReportService>();

        return builder;
    }
}
