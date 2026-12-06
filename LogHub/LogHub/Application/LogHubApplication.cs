using LogHub.Configuration;
using LogHub.Processing;

namespace LogHub.Application;

/// <summary>Runs the configured LogHub processing scenario.</summary>
public sealed class LogHubApplication(LogProcessor processor, IConfigService configuration)
{
    public int Run()
    {
        var configuredPath = configuration.GetValue("LogHub:InputPath") ?? "samples/nginx-error.log";
        var inputPath = Path.IsPathRooted(configuredPath)
            ? configuredPath
            : Path.Combine(AppContext.BaseDirectory, configuredPath);

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input log file was not found: {inputPath}");
            return 1;
        }

        var result = processor.Process(File.ReadLines(inputPath));
        Console.WriteLine($"LogHub finished. Written: {result.Written}; skipped: {result.Skipped}.");
        return 0;
    }
}
