using LogHub.Domain;

namespace LogHub.Notifications;

public interface ILogPushObserver { void OnRecordProcessed(LogRecord record); }
public interface ILogPullObserver { void OnRecordProcessed(LogEventSource source); }

public sealed class LogEventSource
{
    public LogRecord? CurrentRecord { get; internal set; }
}

public sealed class LogEventPublisher
{
    private readonly List<ILogPushObserver> _pushObservers = new();
    private readonly List<ILogPullObserver> _pullObservers = new();
    private readonly LogEventSource _source = new();

    public void Subscribe(ILogPushObserver observer) => _pushObservers.Add(observer);
    public void Subscribe(ILogPullObserver observer) => _pullObservers.Add(observer);
    public void Unsubscribe(ILogPushObserver observer) => _pushObservers.Remove(observer);
    public void Unsubscribe(ILogPullObserver observer) => _pullObservers.Remove(observer);

    public void Publish(LogRecord record)
    {
        ArgumentNullException.ThrowIfNull(record);
        _source.CurrentRecord = record;
        foreach (var observer in _pushObservers.ToArray())
            try { observer.OnRecordProcessed(record); } catch { /* isolate subscribers */ }
        foreach (var observer in _pullObservers.ToArray())
            try { observer.OnRecordProcessed(_source); } catch { /* isolate subscribers */ }
    }
}

public sealed class ProcessedRecordCounter : ILogPushObserver
{
    public int Count { get; private set; }
    public void OnRecordProcessed(LogRecord record) => Count++;
}

public sealed class CriticalAlertObserver(Action<LogRecord> alert) : ILogPushObserver
{
    public void OnRecordProcessed(LogRecord record)
    {
        if (record.Severity.Equals("critical", StringComparison.OrdinalIgnoreCase) ||
            record.Severity.Equals("crit", StringComparison.OrdinalIgnoreCase))
            alert(record);
    }
}

public sealed class ConsoleLogObserver : ILogPushObserver
{
    public void OnRecordProcessed(LogRecord record) =>
        Console.WriteLine($"Processed [{record.Severity}] {record.Message}");
}
