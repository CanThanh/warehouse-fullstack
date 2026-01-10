using MediatR;
using BuildingBlocks.Common;
using Asset.Data;
using Asset.Entities;
using Microsoft.EntityFrameworkCore;
using ClosedXML.Excel;
using System.Globalization;

namespace Asset.Features.Excel;

// Export Assets to Excel
public record ExportAssetsToExcelQuery(
    Guid? CategoryId = null,
    Guid? DepartmentId = null,
    AssetStatus? Status = null
) : IRequest<Result<ExcelExportResult>>;

public record ExcelExportResult(
    byte[] FileContent,
    string FileName,
    string ContentType
);

public class ExportAssetsToExcelQueryHandler : IRequestHandler<ExportAssetsToExcelQuery, Result<ExcelExportResult>>
{
    private readonly AssetDbContext _context;

    public ExportAssetsToExcelQueryHandler(AssetDbContext context)
    {
        _context = context;
    }

    public async Task<Result<ExcelExportResult>> Handle(ExportAssetsToExcelQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Assets
            .Where(a => !a.IsDeleted)
            .Include(a => a.Category)
            .Include(a => a.Department)
            .AsQueryable();

        if (request.CategoryId.HasValue)
            query = query.Where(a => a.CategoryId == request.CategoryId.Value);

        if (request.DepartmentId.HasValue)
            query = query.Where(a => a.DepartmentId == request.DepartmentId.Value);

        if (request.Status.HasValue)
            query = query.Where(a => a.Status == request.Status.Value);

        var assets = await query.OrderBy(a => a.Code).ToListAsync(cancellationToken);

        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("Danh sách tài sản");

        // Header row
        var headers = new[]
        {
            "STT", "Mã tài sản", "Tên tài sản", "Danh mục", "Phòng ban/Đơn vị",
            "Nguyên giá", "Giá trị còn lại", "Đã khấu hao", "Ngày mua",
            "Ngày SD", "Thời gian KH (tháng)", "Số serial", "Model",
            "Nhà sản xuất", "Vị trí", "Trạng thái", "Bảo hành đến", "Barcode"
        };

        for (int i = 0; i < headers.Length; i++)
        {
            worksheet.Cell(1, i + 1).Value = headers[i];
            worksheet.Cell(1, i + 1).Style.Font.Bold = true;
            worksheet.Cell(1, i + 1).Style.Fill.BackgroundColor = XLColor.LightBlue;
        }

        // Data rows
        int row = 2;
        foreach (var asset in assets)
        {
            worksheet.Cell(row, 1).Value = row - 1;
            worksheet.Cell(row, 2).Value = asset.Code;
            worksheet.Cell(row, 3).Value = asset.Name;
            worksheet.Cell(row, 4).Value = asset.Category.Name;
            worksheet.Cell(row, 5).Value = asset.Department.Name;
            worksheet.Cell(row, 6).Value = asset.OriginalValue;
            worksheet.Cell(row, 7).Value = asset.CurrentValue;
            worksheet.Cell(row, 8).Value = asset.AccumulatedDepreciation;
            worksheet.Cell(row, 9).Value = asset.AcquisitionDate.ToString("dd/MM/yyyy");
            worksheet.Cell(row, 10).Value = asset.UsageStartDate?.ToString("dd/MM/yyyy") ?? "";
            worksheet.Cell(row, 11).Value = asset.UsefulLifeMonths;
            worksheet.Cell(row, 12).Value = asset.SerialNumber ?? "";
            worksheet.Cell(row, 13).Value = asset.Model ?? "";
            worksheet.Cell(row, 14).Value = asset.Manufacturer ?? "";
            worksheet.Cell(row, 15).Value = asset.Location ?? "";
            worksheet.Cell(row, 16).Value = GetStatusText(asset.Status);
            worksheet.Cell(row, 17).Value = asset.WarrantyEndDate?.ToString("dd/MM/yyyy") ?? "";
            worksheet.Cell(row, 18).Value = asset.Barcode ?? "";
            row++;
        }

        // Auto-fit columns
        worksheet.Columns().AdjustToContents();

        // Format currency columns
        worksheet.Column(6).Style.NumberFormat.Format = "#,##0";
        worksheet.Column(7).Style.NumberFormat.Format = "#,##0";
        worksheet.Column(8).Style.NumberFormat.Format = "#,##0";

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);

        var fileName = $"DanhSachTaiSan_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

        return Result.Success(new ExcelExportResult(
            stream.ToArray(),
            fileName,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
        ));
    }

    private static string GetStatusText(AssetStatus status) => status switch
    {
        AssetStatus.Active => "Đang sử dụng",
        AssetStatus.UnderRepair => "Đang sửa chữa",
        AssetStatus.Disposed => "Đã thanh lý",
        AssetStatus.Lost => "Mất/Hỏng",
        AssetStatus.PendingDisposal => "Chờ thanh lý",
        _ => "Không xác định"
    };
}

// Import Assets from Excel
public record ImportAssetsFromExcelCommand(
    byte[] FileContent,
    bool ValidateOnly = false
) : IRequest<Result<ImportAssetsResult>>;

public record ImportAssetsResult(
    int TotalRows,
    int SuccessCount,
    int ErrorCount,
    List<ImportRowError> Errors
);

public record ImportRowError(
    int RowNumber,
    string AssetCode,
    string ErrorMessage
);

public class ImportAssetsFromExcelCommandHandler : IRequestHandler<ImportAssetsFromExcelCommand, Result<ImportAssetsResult>>
{
    private readonly AssetDbContext _context;

    public ImportAssetsFromExcelCommandHandler(AssetDbContext context)
    {
        _context = context;
    }

    public async Task<Result<ImportAssetsResult>> Handle(ImportAssetsFromExcelCommand request, CancellationToken cancellationToken)
    {
        var errors = new List<ImportRowError>();
        var assetsToAdd = new List<Entities.Asset>();

        using var stream = new MemoryStream(request.FileContent);
        using var workbook = new XLWorkbook(stream);
        var worksheet = workbook.Worksheet(1);

        var rows = worksheet.RowsUsed().Skip(1); // Skip header
        int rowNumber = 1;

        // Pre-load categories and departments for lookup
        var categories = await _context.AssetCategories
            .Where(c => !c.IsDeleted)
            .ToDictionaryAsync(c => c.Code.ToUpper(), cancellationToken);

        var departments = await _context.Departments
            .Where(d => !d.IsDeleted)
            .ToDictionaryAsync(d => d.Code.ToUpper(), cancellationToken);

        var existingCodes = await _context.Assets
            .Where(a => !a.IsDeleted)
            .Select(a => a.Code.ToUpper())
            .ToHashSetAsync(cancellationToken);

        foreach (var row in rows)
        {
            rowNumber++;
            var assetCode = row.Cell(2).GetString().Trim();

            try
            {
                if (string.IsNullOrWhiteSpace(assetCode))
                {
                    errors.Add(new ImportRowError(rowNumber, "", "Mã tài sản không được để trống"));
                    continue;
                }

                if (existingCodes.Contains(assetCode.ToUpper()))
                {
                    errors.Add(new ImportRowError(rowNumber, assetCode, "Mã tài sản đã tồn tại"));
                    continue;
                }

                var name = row.Cell(3).GetString().Trim();
                if (string.IsNullOrWhiteSpace(name))
                {
                    errors.Add(new ImportRowError(rowNumber, assetCode, "Tên tài sản không được để trống"));
                    continue;
                }

                var categoryCode = row.Cell(4).GetString().Trim().ToUpper();
                if (!categories.TryGetValue(categoryCode, out var category))
                {
                    errors.Add(new ImportRowError(rowNumber, assetCode, $"Danh mục '{categoryCode}' không tồn tại"));
                    continue;
                }

                var departmentCode = row.Cell(5).GetString().Trim().ToUpper();
                if (!departments.TryGetValue(departmentCode, out var department))
                {
                    errors.Add(new ImportRowError(rowNumber, assetCode, $"Phòng ban '{departmentCode}' không tồn tại"));
                    continue;
                }

                if (!decimal.TryParse(row.Cell(6).GetString(), NumberStyles.Any, CultureInfo.InvariantCulture, out var originalValue))
                {
                    errors.Add(new ImportRowError(rowNumber, assetCode, "Nguyên giá không hợp lệ"));
                    continue;
                }

                if (!DateTime.TryParseExact(row.Cell(9).GetString(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var acquisitionDate))
                {
                    errors.Add(new ImportRowError(rowNumber, assetCode, "Ngày mua không hợp lệ (định dạng: dd/MM/yyyy)"));
                    continue;
                }

                int.TryParse(row.Cell(11).GetString(), out var usefulLifeMonths);
                if (usefulLifeMonths <= 0) usefulLifeMonths = category.DefaultUsefulLifeMonths;

                var asset = new Entities.Asset
                {
                    Code = assetCode,
                    Name = name,
                    CategoryId = category.Id,
                    DepartmentId = department.Id,
                    OriginalValue = originalValue,
                    CurrentValue = originalValue,
                    AccumulatedDepreciation = 0,
                    AcquisitionDate = acquisitionDate,
                    UsageStartDate = acquisitionDate,
                    UsefulLifeMonths = usefulLifeMonths,
                    DepreciationMethod = category.DefaultDepreciationMethod,
                    DepreciationRate = category.DepreciationRate,
                    SerialNumber = row.Cell(12).GetString().Trim(),
                    Model = row.Cell(13).GetString().Trim(),
                    Manufacturer = row.Cell(14).GetString().Trim(),
                    Location = row.Cell(15).GetString().Trim(),
                    Status = AssetStatus.Active,
                    Barcode = row.Cell(18).GetString().Trim(),
                    DepreciationEndDate = acquisitionDate.AddMonths(usefulLifeMonths)
                };

                assetsToAdd.Add(asset);
                existingCodes.Add(assetCode.ToUpper()); // Prevent duplicates in same import
            }
            catch (Exception ex)
            {
                errors.Add(new ImportRowError(rowNumber, assetCode, $"Lỗi xử lý: {ex.Message}"));
            }
        }

        if (!request.ValidateOnly && assetsToAdd.Any())
        {
            _context.Assets.AddRange(assetsToAdd);
            await _context.SaveChangesAsync(cancellationToken);
        }

        return Result.Success(new ImportAssetsResult(
            rowNumber - 1,
            assetsToAdd.Count,
            errors.Count,
            errors
        ));
    }
}

// Get Import Template
public record GetImportTemplateQuery() : IRequest<Result<ExcelExportResult>>;

public class GetImportTemplateQueryHandler : IRequestHandler<GetImportTemplateQuery, Result<ExcelExportResult>>
{
    public Task<Result<ExcelExportResult>> Handle(GetImportTemplateQuery request, CancellationToken cancellationToken)
    {
        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("Template");

        var headers = new[]
        {
            "STT", "Mã tài sản (*)", "Tên tài sản (*)", "Mã danh mục (*)", "Mã phòng ban (*)",
            "Nguyên giá (*)", "Giá trị còn lại", "Đã khấu hao", "Ngày mua (*) (dd/MM/yyyy)",
            "Ngày SD (dd/MM/yyyy)", "Thời gian KH (tháng)", "Số serial", "Model",
            "Nhà sản xuất", "Vị trí", "Trạng thái", "Bảo hành đến (dd/MM/yyyy)", "Barcode"
        };

        for (int i = 0; i < headers.Length; i++)
        {
            worksheet.Cell(1, i + 1).Value = headers[i];
            worksheet.Cell(1, i + 1).Style.Font.Bold = true;
            if (headers[i].Contains("(*)"))
                worksheet.Cell(1, i + 1).Style.Fill.BackgroundColor = XLColor.LightYellow;
            else
                worksheet.Cell(1, i + 1).Style.Fill.BackgroundColor = XLColor.LightGray;
        }

        // Sample data
        worksheet.Cell(2, 1).Value = 1;
        worksheet.Cell(2, 2).Value = "TS-2024-XXX";
        worksheet.Cell(2, 3).Value = "Tên tài sản mẫu";
        worksheet.Cell(2, 4).Value = "COMPUTER";
        worksheet.Cell(2, 5).Value = "IT-DEPT";
        worksheet.Cell(2, 6).Value = 10000000;
        worksheet.Cell(2, 9).Value = DateTime.Today.ToString("dd/MM/yyyy");

        worksheet.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);

        return Task.FromResult(Result.Success(new ExcelExportResult(
            stream.ToArray(),
            "MauNhapTaiSan.xlsx",
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
        )));
    }
}
