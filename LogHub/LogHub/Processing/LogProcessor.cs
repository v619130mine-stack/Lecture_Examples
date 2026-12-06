using LogHub.Filtering;
using LogHub.Formatting;
using LogHub.Parsing;
using LogHub.Sinks;

namespace LogHub.Processing;

/// <summary>Coordinates the pipeline; all collaborators arrive through the constructor.</summary>
public sealed class LogProcessor(
    NginxErrorLogParser nginxParser,
    PipeDelimitedLogParser legacyParser,
    SeverityFilter filter,
    LogFormatter formatter,
    IEnumerable<ILogSink> sinks)
{
    private readonly ILogSink[] _sinks = sinks.ToArray();

    public ProcessResult Process(IEnumerable<string> lines)
    {
        ArgumentNullException.ThrowIfNull(lines);
        var written = 0;
        var skipped = 0;

        foreach (var line in lines)
        {
            // Variant 12 uses Nginx error.log; the second parser preserves Lab 4 compatibility.
            var record = nginxParser.Parse(line) ?? legacyParser.Parse(line);
            if (record is null || !filter.Allows(record.Severity))
            {
                skipped++;
                continue;
            }

            var formatted = formatter.Format(record);
            foreach (var sink in _sinks) sink.Write(record, formatted);
            written++;
        }

        return new ProcessResult(written, skipped);
    }
}
