using LogHub.Domain;

namespace LogHub.Filtering;

public sealed class SeverityRecordFilter(string minimumSeverity) : ILogRecordFilter
{
    private readonly int _minimum = SeverityFilter.ToRank(minimumSeverity);
    public bool IsAllowed(LogRecord record) => SeverityFilter.ToRank(record.Severity) >= _minimum;
}
