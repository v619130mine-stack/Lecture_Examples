using Microsoft.Extensions.Configuration;

namespace LogHub.Configuration;

/// <summary>
/// Ordinary service. Its lifetime and sharing policy are controlled by the DI container,
/// not by a static global accessor.
/// </summary>
public sealed class ConfigService(IConfiguration configuration) : IConfigService
{
    public string? GetValue(string key)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        return configuration[key];
    }

    public void SetValue(string key, string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        ArgumentNullException.ThrowIfNull(value);
        configuration[key] = value;
    }
}
