using MediatR;
using BuildingBlocks.Common;
using Asset.Data;
using Microsoft.EntityFrameworkCore;
using QRCoder;

namespace Asset.Features.Barcode;

// Generate QR Code
public record GenerateQRCodeQuery(
    Guid AssetId,
    int Size = 10
) : IRequest<Result<BarcodeResult>>;

public record BarcodeResult(
    byte[] ImageData,
    string ContentType,
    string AssetCode
);

public class GenerateQRCodeQueryHandler : IRequestHandler<GenerateQRCodeQuery, Result<BarcodeResult>>
{
    private readonly AssetDbContext _context;

    public GenerateQRCodeQueryHandler(AssetDbContext context)
    {
        _context = context;
    }

    public async Task<Result<BarcodeResult>> Handle(GenerateQRCodeQuery request, CancellationToken cancellationToken)
    {
        var asset = await _context.Assets
            .Include(a => a.Category)
            .Include(a => a.Department)
            .FirstOrDefaultAsync(a => a.Id == request.AssetId && !a.IsDeleted, cancellationToken);

        if (asset == null)
            return Result.Failure<BarcodeResult>("Asset not found");

        // Create QR content with asset details
        var qrContent = $"ASSET:{asset.Code}|{asset.Name}|{asset.Category.Name}|{asset.Department.Name}";

        using var qrGenerator = new QRCodeGenerator();
        var qrCodeData = qrGenerator.CreateQrCode(qrContent, QRCodeGenerator.ECCLevel.M);
        using var qrCode = new PngByteQRCode(qrCodeData);
        var qrCodeImage = qrCode.GetGraphic(request.Size);

        return Result.Success(new BarcodeResult(
            qrCodeImage,
            "image/png",
            asset.Code
        ));
    }
}

// Generate Barcode (using QR as fallback - simpler approach)
public record GenerateBarcodeQuery(
    Guid AssetId,
    int Size = 8
) : IRequest<Result<BarcodeResult>>;

public class GenerateBarcodeQueryHandler : IRequestHandler<GenerateBarcodeQuery, Result<BarcodeResult>>
{
    private readonly AssetDbContext _context;

    public GenerateBarcodeQueryHandler(AssetDbContext context)
    {
        _context = context;
    }

    public async Task<Result<BarcodeResult>> Handle(GenerateBarcodeQuery request, CancellationToken cancellationToken)
    {
        var asset = await _context.Assets
            .FirstOrDefaultAsync(a => a.Id == request.AssetId && !a.IsDeleted, cancellationToken);

        if (asset == null)
            return Result.Failure<BarcodeResult>("Asset not found");

        var barcodeContent = asset.Barcode ?? asset.Code;

        // Using QR code as a more portable alternative to traditional barcodes
        using var qrGenerator = new QRCodeGenerator();
        var qrCodeData = qrGenerator.CreateQrCode(barcodeContent, QRCodeGenerator.ECCLevel.L);
        using var qrCode = new PngByteQRCode(qrCodeData);
        var qrCodeImage = qrCode.GetGraphic(request.Size);

        return Result.Success(new BarcodeResult(
            qrCodeImage,
            "image/png",
            asset.Code
        ));
    }
}

// Lookup Asset by Barcode/QR Code
public record LookupAssetByCodeQuery(string Code) : IRequest<Result<AssetLookupResult>>;

public record AssetLookupResult(
    Guid Id,
    string Code,
    string Name,
    string CategoryName,
    string DepartmentName,
    decimal OriginalValue,
    decimal CurrentValue,
    string? SerialNumber,
    string? Location,
    string Status,
    DateTime? WarrantyEndDate,
    string? ImageUrl
);

public class LookupAssetByCodeQueryHandler : IRequestHandler<LookupAssetByCodeQuery, Result<AssetLookupResult>>
{
    private readonly AssetDbContext _context;

    public LookupAssetByCodeQueryHandler(AssetDbContext context)
    {
        _context = context;
    }

    public async Task<Result<AssetLookupResult>> Handle(LookupAssetByCodeQuery request, CancellationToken cancellationToken)
    {
        var searchCode = request.Code.Trim();

        // Parse QR code format if detected
        if (searchCode.StartsWith("ASSET:"))
        {
            var parts = searchCode.Substring(6).Split('|');
            if (parts.Length > 0)
                searchCode = parts[0];
        }

        var asset = await _context.Assets
            .Include(a => a.Category)
            .Include(a => a.Department)
            .FirstOrDefaultAsync(a => 
                !a.IsDeleted && 
                (a.Code == searchCode || a.Barcode == searchCode), 
                cancellationToken);

        if (asset == null)
            return Result.Failure<AssetLookupResult>("Asset not found");

        var statusText = asset.Status switch
        {
            Entities.AssetStatus.Active => "Đang sử dụng",
            Entities.AssetStatus.UnderRepair => "Đang sửa chữa",
            Entities.AssetStatus.Disposed => "Đã thanh lý",
            Entities.AssetStatus.Lost => "Mất/Hỏng",
            Entities.AssetStatus.PendingDisposal => "Chờ thanh lý",
            _ => "Không xác định"
        };

        return Result.Success(new AssetLookupResult(
            asset.Id,
            asset.Code,
            asset.Name,
            asset.Category.Name,
            asset.Department.Name,
            asset.OriginalValue,
            asset.CurrentValue,
            asset.SerialNumber,
            asset.Location,
            statusText,
            asset.WarrantyEndDate,
            asset.ImageUrl
        ));
    }
}

// Generate Print Label (QR with asset info as simple text)
public record GeneratePrintLabelQuery(
    Guid AssetId,
    int Size = 10
) : IRequest<Result<PrintLabelResult>>;

public record PrintLabelResult(
    byte[] QrImageData,
    string ContentType,
    string AssetCode,
    string AssetName,
    string CategoryName,
    string DepartmentName,
    string? SerialNumber
);

public class GeneratePrintLabelQueryHandler : IRequestHandler<GeneratePrintLabelQuery, Result<PrintLabelResult>>
{
    private readonly AssetDbContext _context;

    public GeneratePrintLabelQueryHandler(AssetDbContext context)
    {
        _context = context;
    }

    public async Task<Result<PrintLabelResult>> Handle(GeneratePrintLabelQuery request, CancellationToken cancellationToken)
    {
        var asset = await _context.Assets
            .Include(a => a.Category)
            .Include(a => a.Department)
            .FirstOrDefaultAsync(a => a.Id == request.AssetId && !a.IsDeleted, cancellationToken);

        if (asset == null)
            return Result.Failure<PrintLabelResult>("Asset not found");

        // Generate QR code
        var qrContent = $"ASSET:{asset.Code}";
        using var qrGenerator = new QRCodeGenerator();
        var qrCodeData = qrGenerator.CreateQrCode(qrContent, QRCodeGenerator.ECCLevel.M);
        using var qrCode = new PngByteQRCode(qrCodeData);
        var qrBytes = qrCode.GetGraphic(request.Size);

        return Result.Success(new PrintLabelResult(
            qrBytes,
            "image/png",
            asset.Code,
            asset.Name,
            asset.Category.Name,
            asset.Department.Name,
            asset.SerialNumber
        ));
    }
}
