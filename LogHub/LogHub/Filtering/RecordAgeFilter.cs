using LogHub.Domain;

namespace LogHub.Filtering;

public sealed class RecordAgeFilter(TimeSpan maximumAge, Func<DateTime>? clock = null) : ILogRecordFilter
{
    private readonly Func<DateTime> _clock = clock ?? (() => DateTime.Now);
    public bool IsAllowed(LogRecord record) => record.Timestamp >= _clock().Subtract(maximumAge);
}
