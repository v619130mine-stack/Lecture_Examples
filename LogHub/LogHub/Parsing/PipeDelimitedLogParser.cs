using System.Globalization;
using LogHub.Domain;

namespace LogHub.Parsing;

/// <summary>
/// Compatibility parser for the original LogProcessingModule input:
/// date|severity|message. It preserves the original severity text and
/// uses the same invariant-culture date parsing rules.
/// </summary>
public sealed class PipeDelimitedLogParser
{
    public LogRecord? Parse(string line)
    {
        ArgumentNullException.ThrowIfNull(line);
        var parts = line.Split('|', 3);
        if (parts.Length != 3 ||
            !DateTime.TryParse(parts[0], CultureInfo.InvariantCulture,
                DateTimeStyles.None, out var date))
        {
            return null;
        }

        return new LogRecord(
            date,
            parts[1].Trim(),
            parts[2].Trim(),
            null,
            0,
            0,
            null);
    }
}
