using LogHub.Application;
using LogHub.Configuration;
using LogHub.Filtering;
using LogHub.Formatting;
using LogHub.Parsing;
using LogHub.Processing;
using LogHub.Sinks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace LogHub;

/// <summary>The single composition root and application entry point.</summary>
public static class Program
{
    public static int Main(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
            .Build();

        var services = new ServiceCollection();
        services.AddSingleton<IConfiguration>(configuration);
        services.AddSingleton<IConfigService, ConfigService>();
        services.AddSingleton<NginxErrorLogParser>();
        services.AddSingleton<PipeDelimitedLogParser>();
        services.AddSingleton(_ => new SeverityFilter(configuration["LogHub:MinimumSeverity"] ?? "info"));
        services.AddSingleton<LogFormatter>();
        services.AddSingleton<ILogSink>(_ =>
            new SqliteLogSink(ResolvePath(configuration["LogHub:DatabasePath"], "logs.db")));

        var profile = configuration["LogHub:Profile"]?.Trim().ToLowerInvariant();
        switch (profile)
        {
            case "console":
                services.AddSingleton<ILogSink, ConsoleLogSink>();
                break;
            case "file":
                services.AddSingleton<ILogSink>(_ =>
                    new FileLogSink(ResolvePath(configuration["LogHub:OutputPath"], "logs-output.txt")));
                break;
            default:
                Console.Error.WriteLine("Unknown LogHub profile. Use 'console' or 'file' in appsettings.json.");
                return 2;
        }

        services.AddSingleton<LogProcessor>();
        services.AddSingleton<LogHubApplication>();

        // IServiceProvider is resolved exactly once, at the application entry point.
        using var provider = services.BuildServiceProvider();
        return provider.GetRequiredService<LogHubApplication>().Run();
    }

    private static string ResolvePath(string? configuredPath, string fallback)
    {
        var path = string.IsNullOrWhiteSpace(configuredPath) ? fallback : configuredPath;
        return Path.IsPathRooted(path) ? path : Path.Combine(AppContext.BaseDirectory, path);
    }
}
