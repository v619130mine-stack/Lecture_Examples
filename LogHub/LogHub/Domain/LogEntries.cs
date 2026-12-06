namespace LogHub.Domain;

public interface ILogEntryVisitor
{
    void Visit(SimpleLogEntry entry);
    void Visit(ExceptionLogEntry entry);
    void Visit(MetricLogEntry entry);
}

public abstract record LogEntry(DateTime Timestamp, string Severity, string Message)
{
    public abstract void Accept(ILogEntryVisitor visitor);
}

public sealed record SimpleLogEntry(DateTime Timestamp, string Severity, string Message)
    : LogEntry(Timestamp, Severity, Message)
{
    public override void Accept(ILogEntryVisitor visitor) => visitor.Visit(this);
}

public sealed record ExceptionLogEntry(DateTime Timestamp, string Severity, string Message, string StackTrace)
    : LogEntry(Timestamp, Severity, Message)
{
    public override void Accept(ILogEntryVisitor visitor) => visitor.Visit(this);
}

public sealed record MetricLogEntry(DateTime Timestamp, string Severity, string Message, double Value, string MetricName)
    : LogEntry(Timestamp, Severity, Message)
{
    public override void Accept(ILogEntryVisitor visitor) => visitor.Visit(this);
}
