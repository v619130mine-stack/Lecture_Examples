using System.Globalization;
using LogHub.Domain;

namespace LogHub.Formatting;

public sealed class TextLogEntryVisitor : ILogEntryVisitor
{
    public string? Result { get; private set; }
    public void Visit(SimpleLogEntry entry) => Result = $"{entry.Timestamp:O} [{entry.Severity}] {entry.Message}";
    public void Visit(ExceptionLogEntry entry) => Result = $"{entry.Timestamp:O} [{entry.Severity}] {entry.Message}{Environment.NewLine}{entry.StackTrace}";
    public void Visit(MetricLogEntry entry) => Result = $"{entry.Timestamp:O} [{entry.Severity}] {entry.MetricName}={entry.Value.ToString(CultureInfo.InvariantCulture)} ({entry.Message})";
}

public sealed class LogEntryStatisticsVisitor : ILogEntryVisitor
{
    public int SimpleCount { get; private set; }
    public int ExceptionCount { get; private set; }
    public int MetricCount { get; private set; }
    public double MetricTotal { get; private set; }
    public void Visit(SimpleLogEntry entry) => SimpleCount++;
    public void Visit(ExceptionLogEntry entry) => ExceptionCount++;
    public void Visit(MetricLogEntry entry) { MetricCount++; MetricTotal += entry.Value; }
}
