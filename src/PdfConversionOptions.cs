namespace PdfToJpgTool;

internal sealed record PdfConversionOptions(
    IReadOnlyList<string> PdfFiles,
    string? OutputDirectory,
    int Dpi,
    long JpegQuality,
    string PageRange,
    bool OverwriteExisting,
    int PageNumberDigits
);
