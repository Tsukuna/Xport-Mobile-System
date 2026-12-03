# Xport Mobile System

A small ASP.NET Core Web API for managing a mobile phone inventory and recording sales. Its main purpose is a learning project for generating Excel sales reports with **ClosedXML** — no Microsoft Office Interop required.

## Overview

Xport Mobile System exposes a REST API for:

- Managing a catalog of mobile phones and their stock
- Recording sales, which automatically reduces stock
- Downloading **Daily**, **Weekly**, and **Monthly** sales reports as styled `.xlsx` files

Data is stored in a single SQLite database file. Reports are written with EF Core for data access and ClosedXML for formatting (headers, currency/date formats, totals with formulas, Excel tables, auto-fit columns).

**Stack:** .NET 10 · ASP.NET Core Minimal hosting + Controllers · EF Core 10 + SQLite · ClosedXML 0.105 · Scalar/OpenAPI

## Features

### Phones
- List phones (active only by default, `includeInactive=true` to include all)
- Get a phone by ID
- Add a new phone (brand, model, storage, color, cost price, selling price, stock)
- Update phone details and active status
- Soft-delete (deactivate) a phone
- Input validation for required fields and non-negative prices/stock

### Sales
- Record a sale (phone, quantity, unit sold price, optional date, customer name, note)
- Automatically decrease phone stock
- Reject sales that exceed available stock or target inactive phones
- List sales with computed total amount and profit per sale

### Excel Reports (ClosedXML)
- Daily report for a selected date
- Weekly report for a 7-day range starting from a selected date
- Monthly report for a selected year and month

Every generated report is saved to the `Reports/` folder under the Web API content root and also returned as a file download.

## Project Structure

```
Xport-Mobile-System/
├── XportMobile.WebApi/            → API entry point, controllers, configuration
│   ├── Controllers/
│   │   ├── BaseController.cs      → Maps Result types to HTTP responses
│   │   ├── PhonesController.cs
│   │   ├── SalesController.cs
│   │   └── ReportsController.cs
│   ├── Program.cs
│   ├── appsettings.json
│   └── XportMobile.WebApi.http    → Sample requests
│
├── XportMobile.Domain/            → Feature slices and business logic
│   ├── FeatureManager.cs          → DI registration + SQLite setup
│   └── Features/
│       ├── Phones/
│       │   ├── Interfaces/
│       │   ├── Models/
│       │   └── Services/
│       ├── Sales/
│       │   ├── Interfaces/
│       │   ├── Models/
│       │   └── Services/
│       └── Reports/
│           ├── Interfaces/
│           ├── Models/
│           └── Services/
│               ├── ReportService.cs   → Queries sales for a period
│               └── ExcelService.cs    → ClosedXML workbook generation
│
├── XportMobile.Database/          → EF Core, SQLite, entities, migrations, seed data
│   ├── AppDbContext.cs
│   ├── DbSeeder.cs
│   ├── Entities/
│   │   ├── Phone.cs
│   │   └── Sale.cs
│   └── Migrations/
│
├── XportMobile.Shared/            → Result<T> response wrapper
│   └── Result.cs
│
├── PRD.md
├── PLAN.md
└── Xport-Mobile-System.slnx
```

**Dependency direction:** `WebApi → Domain → Database → Shared`

## App Flow

```mermaid
flowchart TD
    Client([API Client]) -->|HTTP Request| Controller[Controller]

    Controller -->|Phones| PhoneService[PhoneService]
    Controller -->|Sales| SalesService[SalesService]
    Controller -->|Reports| ReportService[ReportService]

    PhoneService --> DbContext[(AppDbContext / EF Core)]
    SalesService --> DbContext

    ReportService -->|Query Period Sales| DbContext
    ReportService --> ExcelService[ExcelService]

    ExcelService -->|ClosedXML| Workbook[XLWorkbook]
    Workbook --> ReportsFile[Reports / XLSX File]
    Workbook -->|"Return byte array"| Controller

    DbContext --> SQLite[(SQLite: Data/MobileSales.db)]

    Controller -->|"Result: 200 / 400 / 404 / 500"| Client
    Controller -->|Excel File Download| Client

```

A typical request runs through a controller into a feature service, which uses `AppDbContext` to read or write SQLite. Report requests additionally pass through `ExcelService`, which builds the workbook with ClosedXML, saves a copy to `Reports/`, and returns the file bytes for download.

## API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/phones?includeInactive=false` | List phones |
| GET | `/api/phones/{id}` | Get a phone |
| POST | `/api/phones` | Create a phone |
| PUT | `/api/phones/{id}` | Update a phone |
| DELETE | `/api/phones/{id}` | Deactivate a phone |
| GET | `/api/sales` | List sales |
| POST | `/api/sales` | Record a sale |
| GET | `/api/reports/daily?date=yyyy-MM-dd` | Download daily Excel report |
| GET | `/api/reports/weekly?startDate=yyyy-MM-dd` | Download weekly Excel report |
| GET | `/api/reports/monthly?year=&month=` | Download monthly Excel report |

## Getting Started

```bash
# Restore and build
dotnet build

# Run the API (HTTP profile: http://localhost:5059)
dotnet run --project XportMobile.WebApi

# Open the Scalar API reference (Development only)
# http://localhost:5059/scalar/v1
```

The database is created and migrated automatically on startup, and sample phones and sales are seeded on first run. Sample requests are available in `XportMobile.WebApi/XportMobile.WebApi.http`.

## Data Model

**Phone:** `Id`, `Brand`, `Model`, `Storage`, `Color`, `CostPrice`, `SellingPrice`, `StockQuantity`, `IsActive`, `CreatedAt`

**Sale:** `Id`, `PhoneId (FK)`, `Quantity`, `UnitSoldPrice`, `SaleDate`, `CustomerName?`, `Note?`, `CreatedAt`
