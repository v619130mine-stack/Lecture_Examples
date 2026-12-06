namespace LogHub.Configuration;

/// <summary>Abstraction for reading and changing configuration values.</summary>
public interface IConfigService
{
    string? GetValue(string key);
    void SetValue(string key, string value);
}
