using LogHub.Domain;

namespace LogHub.Filtering;

public sealed class LogFilterChain(IEnumerable<ILogRecordFilter>? filters = null)
{
    private readonly List<ILogRecordFilter> _filters = filters?.ToList() ?? new();
    public IReadOnlyList<ILogRecordFilter> Filters => _filters.AsReadOnly();

    public LogFilterChain Add(ILogRecordFilter filter)
    {
        ArgumentNullException.ThrowIfNull(filter);
        _filters.Add(filter);
        return this;
    }

    public bool IsAllowed(LogRecord record)
    {
        ArgumentNullException.ThrowIfNull(record);
        foreach (var filter in _filters)
            if (!filter.IsAllowed(record)) return false;
        return true;
    }

    public IEnumerable<LogRecord> Apply(IEnumerable<LogRecord> records)
    {
        ArgumentNullException.ThrowIfNull(records);
        foreach (var record in records)
            if (IsAllowed(record)) yield return record;
    }
}
