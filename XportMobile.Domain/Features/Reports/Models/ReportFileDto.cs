namespace XportMobile.Domain.Features.Reports.Models;

public record ReportFileDto(
    byte[] Content,
    string FileName,
    string SavedFilePath);
