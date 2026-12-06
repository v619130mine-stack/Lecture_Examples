using LogHub.Domain;

namespace LogHub.Filtering;

public sealed class DuplicateRecordFilter : ILogRecordFilter
{
    private readonly HashSet<(DateTime Timestamp, string Severity, string Message, int? Code)> _seen = new();
    public bool IsAllowed(LogRecord record) =>
        _seen.Add((record.Timestamp, record.Severity, record.Message, record.ResponseCode));
}
