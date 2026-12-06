using LogHub.Domain;

namespace LogHub.Filtering;

public interface ILogRecordFilter
{
    bool IsAllowed(LogRecord record);
}
