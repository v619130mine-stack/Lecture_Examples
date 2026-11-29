using System.Text.Json;
using LogHub.Domain;

namespace LogHub.Formatting;

/// <summary>Formats parsed records using the output formats supported by the original module.</summary>
public sealed class LogFormatter
{
    public string Format(LogRecord record, string format = "plain")
    {
        ArgumentNullException.ThrowIfNull(record);
        return format.Trim().ToLowerInvariant() switch
        {
            "plain" => FormatPlain(record),
            "json" => JsonSerializer.Serialize(new
            {
                date = record.Timestamp.ToString("O"),
                level = record.Severity.ToLowerInvariant(),
                message = record.Message
            }),
            "csv" => $"{record.Timestamp:O};{record.Severity};{record.Message}",
            _ => record.Message
        };
    }

    private static string FormatPlain(LogRecord record)
    {
        var text = $"{record.Timestamp:yyyy-MM-dd HH:mm:ss} [{record.Severity}] {record.Message}";
        return record.ResponseCode is int code ? $"{text} [HTTP {code}]" : text;
    }
}
