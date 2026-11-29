using LogHub.Domain;
using LogHub.Filtering;
using LogHub.Formatting;
using LogHub.Parsing;
using LogHub.Processing;
using LogHub.Sinks;

namespace LogHub.Tests;

public sealed class LogProcessorTests
{
    [Fact]
    public void Process_ValidLine_SendsRecordToEverySink()
    {
        var first = new MemorySink();
        var second = new MemorySink();
        var processor = CreateProcessor(new[] { first, second });

        var result = processor.Process(new[] { ValidErrorLine("error") });

        Assert.Equal(new ProcessResult(1, 0), result);
        Assert.Single(first.Records);
        Assert.Single(second.Records);
        Assert.Equal(first.Records[0], second.Records[0]);
    }

    [Fact]
    public void Process_InvalidLine_IncrementsSkipped()
    {
        var sink = new MemorySink();
        var result = CreateProcessor(new[] { sink }).Process(new[] { "invalid" });
        Assert.Equal(new ProcessResult(0, 1), result);
        Assert.Empty(sink.Records);
    }

    [Fact]
    public void Process_BelowMinimumSeverity_IsSkipped()
    {
        var sink = new MemorySink();
        var processor = CreateProcessor(new[] { sink }, "error");
        var result = processor.Process(new[] { ValidErrorLine("warn") });
        Assert.Equal(new ProcessResult(0, 1), result);
        Assert.Empty(sink.Records);
    }

    [Fact]
    public void Process_MixedLines_CountsWrittenAndSkipped()
    {
        var sink = new MemorySink();
        var processor = CreateProcessor(new[] { sink }, "info");
        var result = processor.Process(new[] { ValidErrorLine("error"), "bad line", ValidErrorLine("debug") });
        Assert.Equal(new ProcessResult(1, 2), result);
        Assert.Single(sink.Records);
    }

    [Fact]
    public void Process_UsesFormatterOutput()
    {
        var sink = new MemorySink();
        CreateProcessor(new[] { sink }).Process(new[] { ValidErrorLine("error", "upstream returned HTTP/1.1 502 Bad Gateway") });
        Assert.Contains("[HTTP 502]", sink.FormattedTexts.Single());
    }

    [Fact]
    public void Process_OriginalPipeDelimitedInput_PreservesPlainOutput()
    {
        var sink = new MemorySink();
        var processor = CreateProcessor(new[] { sink }, "Info");

        var result = processor.Process(new[]
        {
            "2024-01-02 03:04:05|Info|  application started  "
        });

        Assert.Equal(new ProcessResult(1, 0), result);
        Assert.Equal(
            "2024-01-02 03:04:05 [Info] application started",
            sink.FormattedTexts.Single());
        Assert.Equal("Info", sink.Records.Single().Severity);
    }

    [Fact]
    public void Process_OriginalPipeDelimitedInput_PreservesMessageSeparators()
    {
        var sink = new MemorySink();
        var result = CreateProcessor(new[] { sink }).Process(new[]
        {
            "2024-01-02 03:04:05|Warning|first|second|third"
        });

        Assert.Equal(new ProcessResult(1, 0), result);
        Assert.Equal(
            "2024-01-02 03:04:05 [Warning] first|second|third",
            sink.FormattedTexts.Single());
    }

    [Fact]
    public void Process_OriginalPipeDelimitedInput_MatchesLegacyWrittenAndSkippedCounters()
    {
        var sink = new MemorySink();
        var processor = CreateProcessor(new[] { sink }, "Warning");

        var result = processor.Process(new[]
        {
            "2024-01-02 03:04:05|Info|below threshold",
            "2024-01-02 03:04:06|Error|accepted",
            "not a valid record",
            "not-a-date|Critical|invalid date"
        });

        // Equivalent to the original sample: malformed and filtered records
        // increment skipped; only the accepted record increments written.
        Assert.Equal(new ProcessResult(1, 3), result);
        Assert.Equal(
            "2024-01-02 03:04:06 [Error] accepted",
            sink.FormattedTexts.Single());
    }

    private static LogProcessor CreateProcessor(IEnumerable<ILogSink> sinks, string minimum = "info") =>
        new(new NginxErrorLogParser(), new SeverityFilter(minimum), new LogFormatter(), sinks);

    private static string ValidErrorLine(string severity, string message = "connection failed") =>
        $"2026/11/29 12:00:00 [{severity}] 123#456: *789 {message}";

    private sealed class MemorySink : ILogSink
    {
        public List<LogRecord> Records { get; } = new();
        public List<string> FormattedTexts { get; } = new();
        public void Write(LogRecord record, string formattedText)
        {
            Records.Add(record);
            FormattedTexts.Add(formattedText);
        }
        public void Dispose() { }
    }
}
