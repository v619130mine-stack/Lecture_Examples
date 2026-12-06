using LogHub.Domain;

namespace LogHub.Sinks;

/// <summary>Writes formatted log records to the console.</summary>
public sealed class ConsoleLogSink : ILogSink
{
    public void Write(LogRecord record, string formattedText) => Console.WriteLine(formattedText);

    public void Dispose() { }
}
