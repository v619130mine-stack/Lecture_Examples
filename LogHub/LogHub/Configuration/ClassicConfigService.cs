using System.Collections.Concurrent;

namespace LogHub.Configuration;

/// <summary>Classic Singleton with a global static access point.</summary>
public sealed class ClassicConfigService : IConfigService
{
    private static readonly ClassicConfigService _instance = new();
    private readonly ConcurrentDictionary<string, string> _values = new(StringComparer.OrdinalIgnoreCase);

    private ClassicConfigService() { }

    public static ClassicConfigService Instance() => _instance;

    public string? GetValue(string key)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        return _values.TryGetValue(key, out var value) ? value : null;
    }

    public void SetValue(string key, string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        ArgumentNullException.ThrowIfNull(value);
        _values[key] = value;
    }
}
