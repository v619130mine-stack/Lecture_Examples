namespace LogHub.Domain;

public sealed record LogRecord(
    DateTime Timestamp,
    string Severity,
    string Message,
    int? ResponseCode,
    long ProcessId,
    long ThreadId,
    long? ConnectionId);
