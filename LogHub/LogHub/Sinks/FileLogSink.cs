using LogHub.Domain;

namespace LogHub.Sinks;

public sealed class FileLogSink : ILogSink
{
    private readonly StreamWriter _writer;

    public FileLogSink() : this("logs-output.txt") { }

    public FileLogSink(string path)
    {
        var fullPath = Path.GetFullPath(path);
        var directory = Path.GetDirectoryName(fullPath);
        if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);
        _writer = new StreamWriter(fullPath, append: true);
    }

    public void Write(LogRecord record, string formattedText)
    {
        _writer.WriteLine(formattedText);
        _writer.Flush();
    }

    public void Dispose() => _writer.Dispose();
}
