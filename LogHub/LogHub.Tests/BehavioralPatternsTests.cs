using LogHub.Domain;
using LogHub.Filtering;
using LogHub.Formatting;
using LogHub.Notifications;
using LogHub.Processing;

namespace LogHub.Tests;

public sealed class BehavioralPatternsTests
{
    private static readonly DateTime Now = new(2026, 12, 6, 12, 0, 0, DateTimeKind.Local);
    private static LogRecord Record(string severity = "error", string message = "failure", DateTime? timestamp = null) =>
        new(timestamp ?? Now, severity, message, 502, 10, 20, 30);

    [Fact] public void SeverityFilter_RejectsBelowThreshold() =>
        Assert.False(new SeverityRecordFilter("error").IsAllowed(Record("info")));

    [Fact] public void AgeFilter_RejectsOldRecords() =>
        Assert.False(new RecordAgeFilter(TimeSpan.FromHours(1), () => Now).IsAllowed(Record(timestamp: Now.AddHours(-2))));

    [Fact] public void DuplicateFilter_RejectsSecondOccurrence()
    {
        var filter = new DuplicateRecordFilter();
        Assert.True(filter.IsAllowed(Record()));
        Assert.False(filter.IsAllowed(Record()));
    }

    [Fact] public void EmptyChain_AllowsAllRecords() =>
        Assert.True(new LogFilterChain().IsAllowed(Record()));

    [Fact] public void ChainOrder_IsPreserved()
    {
        var first = new RecordingFilter("first");
        var second = new RecordingFilter("second");
        var chain = new LogFilterChain(new ILogRecordFilter[] { first, second });
        chain.IsAllowed(Record());
        Assert.Equal(new[] { "first", "second" }, first.Calls.Concat(second.Calls));
    }

    [Fact] public void AddingFilter_DoesNotReplaceExistingFilters()
    {
        var existing = new SeverityRecordFilter("error");
        var chain = new LogFilterChain(new[] { existing }).Add(new RecordAgeFilter(TimeSpan.FromDays(1), () => Now));
        Assert.Same(existing, chain.Filters[0]);
        Assert.Equal(2, chain.Filters.Count);
    }

    [Fact] public void Visitor_FormatsAllConcreteEntryTypes()
    {
        var visitor = new TextLogEntryVisitor();
        new SimpleLogEntry(Now, "info", "started").Accept(visitor);
        Assert.Contains("started", visitor.Result);
        new ExceptionLogEntry(Now, "error", "failed", "at Worker.Run()").Accept(visitor);
        Assert.Contains("Worker.Run", visitor.Result);
        new MetricLogEntry(Now, "info", "load", 12.5, "cpu").Accept(visitor);
        Assert.Contains("cpu=12.5", visitor.Result);
    }

    [Fact] public void StatisticsVisitor_UsesDoubleDispatch()
    {
        var visitor = new LogEntryStatisticsVisitor();
        new SimpleLogEntry(Now, "info", "ok").Accept(visitor);
        new ExceptionLogEntry(Now, "error", "bad", "trace").Accept(visitor);
        new MetricLogEntry(Now, "info", "load", 4, "cpu").Accept(visitor);
        Assert.Equal(1, visitor.SimpleCount);
        Assert.Equal(1, visitor.ExceptionCount);
        Assert.Equal(1, visitor.MetricCount);
        Assert.Equal(4, visitor.MetricTotal);
    }

    [Fact] public void Observer_CanUnsubscribe()
    {
        var publisher = new LogEventPublisher();
        var counter = new ProcessedRecordCounter();
        publisher.Subscribe(counter);
        publisher.Publish(Record());
        publisher.Unsubscribe(counter);
        publisher.Publish(Record(message: "next"));
        Assert.Equal(1, counter.Count);
    }

    [Fact] public void Observer_ExceptionDoesNotBlockOtherSubscribers()
    {
        var publisher = new LogEventPublisher();
        var counter = new ProcessedRecordCounter();
        publisher.Subscribe(new ThrowingObserver());
        publisher.Subscribe(counter);
        publisher.Publish(Record());
        Assert.Equal(1, counter.Count);
    }

    [Fact] public void CriticalObserver_OnlyRaisesCriticalAlerts()
    {
        var alerts = new List<LogRecord>();
        var publisher = new LogEventPublisher();
        publisher.Subscribe(new CriticalAlertObserver(alerts.Add));
        publisher.Publish(Record("error"));
        publisher.Publish(Record("critical"));
        Assert.Single(alerts);
    }

    [Fact] public void PushAndPullObservers_ReceiveSameRecord()
    {
        var pushed = new CapturePushObserver();
        var pulled = new CapturePullObserver();
        var publisher = new LogEventPublisher();
        publisher.Subscribe(pushed);
        publisher.Subscribe(pulled);
        var record = Record();
        publisher.Publish(record);
        Assert.Same(record, pushed.Record);
        Assert.Same(record, pulled.Record);
    }

    [Fact] public void Pipeline_PublishesOnlyAcceptedRecords()
    {
        var counter = new ProcessedRecordCounter();
        var publisher = new LogEventPublisher();
        publisher.Subscribe(counter);
        var pipeline = new LogProcessingPipeline(new LogFilterChain(new[] { new SeverityRecordFilter("error") }), publisher);
        var result = pipeline.Process(new[] { Record("info"), Record("error") });
        Assert.Single(result);
        Assert.Equal(1, counter.Count);
    }

    private sealed class RecordingFilter(string name) : ILogRecordFilter
    {
        public List<string> Calls { get; } = new();
        public bool IsAllowed(LogRecord record) { Calls.Add(name); return true; }
    }
    private sealed class ThrowingObserver : ILogPushObserver
    {
        public void OnRecordProcessed(LogRecord record) => throw new InvalidOperationException("observer failed");
    }
    private sealed class CapturePushObserver : ILogPushObserver
    {
        public LogRecord? Record { get; private set; }
        public void OnRecordProcessed(LogRecord record) => Record = record;
    }
    private sealed class CapturePullObserver : ILogPullObserver
    {
        public LogRecord? Record { get; private set; }
        public void OnRecordProcessed(LogEventSource source) => Record = source.CurrentRecord;
    }
}
