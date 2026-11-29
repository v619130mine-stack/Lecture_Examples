using LogHub.Domain;
using LogHub.Formatting;

namespace LogHub.Tests;

public sealed class LogFormatterTests
{
    private readonly LogFormatter _formatter = new();
    private readonly LogRecord _record = new(
        new DateTime(2024, 1, 2, 3, 4, 5),
        "Warning",
        "message with \"quotes\"",
        null, 1, 2, null);

    [Fact]
    public void Format_Plain_PreservesLegacyOutput()
    {
        Assert.Equal("2024-01-02 03:04:05 [Warning] message with \"quotes\"",
            _formatter.Format(_record));
    }

    [Fact]
    public void Format_Json_ProducesEscapedValidJson()
    {
        var json = _formatter.Format(_record, "json");
        using var document = System.Text.Json.JsonDocument.Parse(json);
        Assert.Equal("warning", document.RootElement.GetProperty("level").GetString());
        Assert.Equal("message with \"quotes\"", document.RootElement.GetProperty("message").GetString());
    }

    [Fact]
    public void Format_Csv_PreservesLegacyLayout()
    {
        Assert.Equal("2024-01-02T03:04:05.0000000;Warning;message with \"quotes\"",
            _formatter.Format(_record, "csv"));
    }

    [Fact]
    public void Format_UnknownFormat_ReturnsMessage()
    {
        Assert.Equal(_record.Message, _formatter.Format(_record, "unknown"));
    }
}
