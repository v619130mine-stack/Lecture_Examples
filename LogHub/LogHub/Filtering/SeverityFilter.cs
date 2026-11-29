namespace LogHub.Filtering;

/// <summary>Applies the minimum severity threshold used by the original sample.</summary>
public sealed class SeverityFilter(string minimumSeverity)
{
    private readonly int _minimum = ToRank(minimumSeverity);

    public bool Allows(string severity) => ToRank(severity) >= _minimum;

    public static int ToRank(string severity) => severity.Trim().ToLowerInvariant() switch
    {
        "debug" => 0,
        "info" or "notice" => 1,
        "warn" or "warning" => 2,
        "error" => 3,
        "crit" or "critical" or "alert" or "emerg" => 4,
        _ => 1
    };
}
