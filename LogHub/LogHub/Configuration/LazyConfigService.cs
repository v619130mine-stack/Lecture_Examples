using System.Collections.Concurrent;

namespace LogHub.Configuration;

/// <summary>Singleton initialized safely through Lazy<T>.</summary>
public sealed class LazyConfigService : IConfigService
{
    private static readonly Lazy<LazyConfigService> _instance =
        new(() => new LazyConfigService());

    private readonly ConcurrentDictionary<string, string> _values = new(StringComparer.OrdinalIgnoreCase);

    private LazyConfigService() { }

    public static LazyConfigService Instance() => _instance.Value;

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
