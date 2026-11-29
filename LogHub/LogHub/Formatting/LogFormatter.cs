using LogHub.Domain;

namespace LogHub.Formatting;

public sealed class LogFormatter
{
    public string Format(LogRecord record)
    {
        var text = $"{record.Timestamp:yyyy-MM-dd HH:mm:ss} [{record.Severity}] {record.Message}";
        return record.ResponseCode is int code ? $"{text} [HTTP {code}]" : text;
    }
}
