using LogHub.Domain;
using Microsoft.Data.Sqlite;

namespace LogHub.Sinks;

public sealed class SqliteLogSink : ILogSink
{
    private readonly SqliteConnection _connection;

    public SqliteLogSink() : this("logs.db") { }

    public SqliteLogSink(string databasePath)
    {
        var fullPath = Path.GetFullPath(databasePath);
        var directory = Path.GetDirectoryName(fullPath);
        if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);
        _connection = new SqliteConnection($"Data Source={fullPath}");
        _connection.Open();
        using var command = _connection.CreateCommand();
        command.CommandText = """
            CREATE TABLE IF NOT EXISTS logs (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                timestamp TEXT NOT NULL,
                severity TEXT NOT NULL,
                message TEXT NOT NULL,
                response_code INTEGER,
                formatted_text TEXT NOT NULL
            );
            """;
        command.ExecuteNonQuery();
    }

    public void Write(LogRecord record, string formattedText)
    {
        using var command = _connection.CreateCommand();
        command.CommandText = """
            INSERT INTO logs(timestamp, severity, message, response_code, formatted_text)
            VALUES ($timestamp, $severity, $message, $responseCode, $formattedText);
            """;
        command.Parameters.AddWithValue("$timestamp", record.Timestamp.ToString("O"));
        command.Parameters.AddWithValue("$severity", record.Severity);
        command.Parameters.AddWithValue("$message", record.Message);
        command.Parameters.AddWithValue("$responseCode", (object?)record.ResponseCode ?? DBNull.Value);
        command.Parameters.AddWithValue("$formattedText", formattedText);
        command.ExecuteNonQuery();
    }

    public void Dispose() => _connection.Dispose();
}
