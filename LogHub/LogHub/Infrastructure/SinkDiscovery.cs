using System.Reflection;
using LogHub.Sinks;

namespace LogHub.Infrastructure;

/// <summary>Finds parameterless sink implementations in the current application assembly.</summary>
public static class SinkDiscovery
{
    public static IReadOnlyList<ILogSink> Discover(Assembly assembly)
    {
        ArgumentNullException.ThrowIfNull(assembly);
        return assembly.GetTypes()
            .Where(type => typeof(ILogSink).IsAssignableFrom(type)
                           && type is { IsAbstract: false, IsInterface: false }
                           && type.GetConstructor(Type.EmptyTypes) is not null)
            .OrderBy(type => type.FullName, StringComparer.Ordinal)
            .Select(type => (ILogSink)Activator.CreateInstance(type)!)
            .ToArray();
    }
}
