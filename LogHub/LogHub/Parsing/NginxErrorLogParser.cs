using System.Globalization;
using System.Text.RegularExpressions;
using LogHub.Domain;

namespace LogHub.Parsing;

/// <summary>Parses the standard Nginx error.log line format.</summary>
public sealed class NginxErrorLogParser
{
    private static readonly Regex LinePattern = new(
        @"^(?<timestamp>\d{4}/\d{2}/\d{2} \d{2}:\d{2}:\d{2}) \[(?<severity>[a-zA-Z]+)\] (?<pid>\d+)#(?<tid>\d+):(?: \*(?<connection>\d+))? (?<message>.*)$",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    private static readonly Regex ResponseCodePattern = new(
        @"(?:HTTP/\d(?:\.\d)?\s+|(?:status|response\s+code)\s*[:=]\s*|invalid status\s+[""']?)(?<code>[1-5]\d{2})\b",
        RegexOptions.Compiled | RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    public LogRecord? Parse(string line)
    {
        ArgumentNullException.ThrowIfNull(line);
        var match = LinePattern.Match(line);
        if (!match.Success || !DateTime.TryParseExact(
                match.Groups["timestamp"].Value,
                "yyyy/MM/dd HH:mm:ss",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var timestamp))
        {
            return null;
        }

        var message = match.Groups["message"].Value;
        int? responseCode = null;
        var codeMatch = ResponseCodePattern.Match(message);
        if (codeMatch.Success && int.TryParse(codeMatch.Groups["code"].Value, out var code))
        {
            responseCode = code;
        }

        return new LogRecord(
            timestamp,
            match.Groups["severity"].Value.ToLowerInvariant(),
            message,
            responseCode,
            long.Parse(match.Groups["pid"].Value, CultureInfo.InvariantCulture),
            long.Parse(match.Groups["tid"].Value, CultureInfo.InvariantCulture),
            match.Groups["connection"].Success
                ? long.Parse(match.Groups["connection"].Value, CultureInfo.InvariantCulture)
                : null);
    }
}
