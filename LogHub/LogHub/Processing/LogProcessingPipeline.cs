using LogHub.Domain;
using LogHub.Filtering;
using LogHub.Notifications;

namespace LogHub.Processing;

public sealed class LogProcessingPipeline(LogFilterChain filters, LogEventPublisher events)
{
    public IReadOnlyList<LogRecord> Process(IEnumerable<LogRecord> records)
    {
        ArgumentNullException.ThrowIfNull(records);
        var accepted = new List<LogRecord>();
        foreach (var record in records)
        {
            if (!filters.IsAllowed(record)) continue;
            accepted.Add(record);
            events.Publish(record);
        }
        return accepted;
    }
}
