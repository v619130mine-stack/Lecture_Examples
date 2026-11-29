using LogHub.Domain;

namespace LogHub.Sinks;

/// <summary>One sink receives a record and its already formatted representation.</summary>
public interface ILogSink : IDisposable
{
    void Write(LogRecord record, string formattedText);
}
