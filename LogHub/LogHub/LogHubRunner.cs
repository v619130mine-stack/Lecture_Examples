using System.Reflection;
using LogHub.Filtering;
using LogHub.Formatting;
using LogHub.Infrastructure;
using LogHub.Parsing;
using LogHub.Processing;

namespace LogHub;

/// <summary>Composition root for the variant 12 file-processing scenario.</summary>
public static class LogHubRunner
{
    public static ProcessResult Run(string inputPath, string minimumSeverity = "info")
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(inputPath);
        var sinks = SinkDiscovery.Discover(Assembly.GetExecutingAssembly());
        try
        {
            var processor = new LogProcessor(
                new NginxErrorLogParser(),
                new SeverityFilter(minimumSeverity),
                new LogFormatter(),
                sinks);
            var result = processor.Process(File.ReadLines(inputPath));
            Console.WriteLine($"Записано: {result.Written}, пропущено: {result.Skipped}");
            return result;
        }
        finally
        {
            foreach (var sink in sinks) sink.Dispose();
        }
    }
}
