using LogHub.Parsing;

namespace LogHub.Tests;

public sealed class NginxErrorLogParserTests
{
    private readonly NginxErrorLogParser _parser = new();

    [Fact]
    public void Parse_ValidErrorLine_ReturnsRecord()
    {
        var record = _parser.Parse("2026/11/29 12:00:00 [error] 123#456: *789 connect() failed");
        Assert.NotNull(record);
        Assert.Equal(new DateTime(2026, 11, 29, 12, 0, 0), record.Timestamp);
        Assert.Equal("error", record.Severity);
        Assert.Equal(123L, record.ProcessId);
        Assert.Equal(456L, record.ThreadId);
        Assert.Equal(789L, record.ConnectionId);
    }

    [Fact]
    public void Parse_InvalidLine_ReturnsNull()
    {
        Assert.Null(_parser.Parse("not an nginx error line"));
    }

    [Fact]
    public void Parse_InvalidDate_ReturnsNull()
    {
        Assert.Null(_parser.Parse("2026/99/99 12:00:00 [error] 123#456: bad date"));
    }

    [Fact]
    public void Parse_LineWithoutConnectionId_StillReturnsRecord()
    {
        var record = _parser.Parse("2026/11/29 12:00:00 [warn] 12#34: worker process started");
        Assert.NotNull(record);
        Assert.Null(record.ConnectionId);
        Assert.Equal("warn", record.Severity);
    }

    [Fact]
    public void Parse_ExplicitHttpStatus_ExtractsResponseCode()
    {
        var record = _parser.Parse("2026/11/29 12:00:00 [error] 123#456: *789 upstream returned HTTP/1.1 502 Bad Gateway");
        Assert.NotNull(record);
        Assert.Equal(502, record.ResponseCode);
    }

    [Fact]
    public void Parse_NoExplicitHttpStatus_DoesNotInventResponseCode()
    {
        var record = _parser.Parse("2026/11/29 12:00:00 [error] 123#456: *789 connect() failed (111: Connection refused)");
        Assert.NotNull(record);
        Assert.Null(record.ResponseCode);
    }
}
