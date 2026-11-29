using LogHub.Filtering;
using LogHub.Formatting;
using LogHub.Parsing;
using LogHub.Sinks;

namespace LogHub.Processing;

/// <summary>Coordinates the pipeline; it knows abstractions, not concrete output devices.</summary>
public sealed class LogProcessor(
    NginxErrorLogParser parser,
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
            // Keep the original LogProcessingModule input contract alongside the
            // variant 12 Nginx format. This preserves legacy behavior while allowing
            // the selected variant's parser to remain independently testable.
            var record = parser.Parse(line) ?? new PipeDelimitedLogParser().Parse(line);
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
