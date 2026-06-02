namespace PdfToJpgTool;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        if (Environment.GetCommandLineArgs().Length > 1)
        {
            Environment.ExitCode = RunCommandLine(Environment.GetCommandLineArgs().Skip(1).ToArray());
            return;
        }

        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }

    private static int RunCommandLine(string[] args)
    {
        try
        {
            if (args.Contains("--help", StringComparer.OrdinalIgnoreCase) ||
                args.Contains("-h", StringComparer.OrdinalIgnoreCase))
            {
                ShowCommandLineHelp();
                return 0;
            }

            var inputFiles = new List<string>();
            string? outputDirectory = null;
            var dpi = 200;
            long quality = 90;
            var pages = string.Empty;
            var overwrite = false;
            var digits = 4;

            for (var i = 0; i < args.Length; i++)
            {
                switch (args[i].ToLowerInvariant())
                {
                    case "--input":
                    case "-i":
                        inputFiles.Add(RequireValue(args, ref i, "--input"));
                        break;
                    case "--output":
                    case "-o":
                        outputDirectory = RequireValue(args, ref i, "--output");
                        break;
                    case "--dpi":
                        dpi = int.Parse(RequireValue(args, ref i, "--dpi"));
                        break;
                    case "--quality":
                        quality = long.Parse(RequireValue(args, ref i, "--quality"));
                        break;
                    case "--pages":
                        pages = RequireValue(args, ref i, "--pages");
                        break;
                    case "--digits":
                        digits = int.Parse(RequireValue(args, ref i, "--digits"));
                        break;
                    case "--overwrite":
                        overwrite = true;
                        break;
                    default:
                        throw new ArgumentException($"未知参数：{args[i]}");
                }
            }

            if (inputFiles.Count == 0)
            {
                throw new ArgumentException("至少需要一个 --input PDF 文件。");
            }

            var logPath = ResolveCommandLineLogPath(outputDirectory, inputFiles[0]);
            Directory.CreateDirectory(Path.GetDirectoryName(logPath)!);
            using var logWriter = new StreamWriter(logPath, append: false);

            var options = new PdfConversionOptions(inputFiles, outputDirectory, dpi, quality, pages, overwrite, digits);
            var converter = new PdfToJpgConverter();
            converter.ConvertAsync(
                options,
                new ImmediateProgress<string>(message =>
                {
                    Console.WriteLine(message);
                    logWriter.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}");
                    logWriter.Flush();
                }),
                new ImmediateProgress<int>(_ => { }),
                CancellationToken.None).GetAwaiter().GetResult();
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine(ex.Message);
            return 1;
        }
    }

    private static string RequireValue(string[] args, ref int index, string name)
    {
        if (index + 1 >= args.Length)
        {
            throw new ArgumentException($"{name} 缺少参数值。");
        }

        index++;
        return args[index];
    }

    private static string ResolveCommandLineLogPath(string? outputDirectory, string firstInputFile)
    {
        var directory = string.IsNullOrWhiteSpace(outputDirectory)
            ? Path.Combine(Path.GetDirectoryName(firstInputFile) ?? Environment.CurrentDirectory, "_jpg_output")
            : outputDirectory;

        return Path.Combine(directory, "conversion-cli.log");
    }

    private static void ShowCommandLineHelp()
    {
        Console.WriteLine("PDF转JPG工具 --input 文件.pdf --output 输出目录 [--dpi 200] [--quality 90] [--pages 1-3,8] [--digits 4] [--overwrite]");
    }

    private sealed class ImmediateProgress<T>(Action<T> handler) : IProgress<T>
    {
        public void Report(T value)
        {
            handler(value);
        }
    }
}
