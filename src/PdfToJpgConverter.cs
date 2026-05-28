using System.Drawing.Imaging;
using PdfiumViewer;

namespace PdfToJpgTool;

internal sealed class PdfToJpgConverter
{
    public async Task ConvertAsync(
        PdfConversionOptions options,
        IProgress<string> log,
        IProgress<int> progress,
        CancellationToken cancellationToken)
    {
        await Task.Run(() => Convert(options, log, progress, cancellationToken), cancellationToken);
    }

    private static void Convert(
        PdfConversionOptions options,
        IProgress<string> log,
        IProgress<int> progress,
        CancellationToken cancellationToken)
    {
        var totalFiles = options.PdfFiles.Count;
        var completedFiles = 0;

        foreach (var pdfFile in options.PdfFiles)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (!File.Exists(pdfFile))
            {
                log.Report($"跳过：文件不存在 - {pdfFile}");
                continue;
            }

            try
            {
                using var document = PdfDocument.Load(pdfFile);
                var pages = PageRangeParser.Parse(options.PageRange, document.PageCount);
                var outputDirectory = ResolveOutputDirectory(pdfFile, options.OutputDirectory, totalFiles);

                Directory.CreateDirectory(outputDirectory);
                log.Report($"开始转换：{Path.GetFileName(pdfFile)}，共 {document.PageCount} 页，计划输出 {pages.Count} 页。");

                foreach (var pageIndex in pages)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    SavePageAsJpeg(document, pdfFile, outputDirectory, pageIndex, options);
                    log.Report($"完成：{Path.GetFileName(pdfFile)} 第 {pageIndex + 1} 页");
                }
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                log.Report($"失败：{Path.GetFileName(pdfFile)} - {ex.Message}");
            }
            finally
            {
                completedFiles++;
                progress.Report((int)Math.Round(completedFiles * 100d / totalFiles));
            }
        }
    }

    private static string ResolveOutputDirectory(string pdfFile, string? selectedOutputDirectory, int totalFiles)
    {
        var baseDirectory = string.IsNullOrWhiteSpace(selectedOutputDirectory)
            ? Path.Combine(Path.GetDirectoryName(pdfFile) ?? Environment.CurrentDirectory, "_jpg_output")
            : selectedOutputDirectory;

        var safeName = Path.GetFileNameWithoutExtension(pdfFile);
        return totalFiles > 1 ? Path.Combine(baseDirectory, safeName) : baseDirectory;
    }

    private static void SavePageAsJpeg(
        PdfDocument document,
        string pdfFile,
        string outputDirectory,
        int pageIndex,
        PdfConversionOptions options)
    {
        var pageSize = document.PageSizes[pageIndex];
        var width = Math.Max(1, (int)Math.Round(pageSize.Width / 72d * options.Dpi));
        var height = Math.Max(1, (int)Math.Round(pageSize.Height / 72d * options.Dpi));

        var baseName = Path.GetFileNameWithoutExtension(pdfFile);
        var outputPath = Path.Combine(outputDirectory, $"{baseName}_page_{pageIndex + 1:000}.jpg");

        if (File.Exists(outputPath) && !options.OverwriteExisting)
        {
            throw new IOException($"输出文件已存在：{outputPath}");
        }

        using var image = document.Render(pageIndex, width, height, options.Dpi, options.Dpi, PdfRenderFlags.Annotations);
        SaveJpeg(image, outputPath, options.JpegQuality);
    }

    private static void SaveJpeg(Image image, string outputPath, long quality)
    {
        var encoder = ImageCodecInfo.GetImageEncoders().First(codec => codec.MimeType == "image/jpeg");
        using var encoderParameters = new EncoderParameters(1);
        encoderParameters.Param[0] = new EncoderParameter(Encoder.Quality, Math.Clamp(quality, 1, 100));
        image.Save(outputPath, encoder, encoderParameters);
    }
}
