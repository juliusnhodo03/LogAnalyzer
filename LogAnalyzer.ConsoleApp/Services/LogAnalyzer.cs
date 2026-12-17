
using LogAnalyzer.ConsoleApp.Models;

namespace LogAnalyzer.ConsoleApp.Services;

public sealed class LogAnalyzer
{
    public IEnumerable<LogLevelCount> GetCountOfEntriesPerLogLevel(
        IEnumerable<LogEntry> logEntries)
    {
        ArgumentNullException.ThrowIfNull(logEntries);

        return logEntries
            .GroupBy(
                entry => entry.LogLevel,
                StringComparer.OrdinalIgnoreCase)
            .Select(group => new LogLevelCount
            {
                LogLevel = group.Key,
                Count = group.Count()
            })
            .OrderByDescending(result => result.Count)
            .ThenBy(result => result.LogLevel);
    }

    public IEnumerable<ErrorService> GetTopErrorServices(
        IEnumerable<LogEntry> logEntries,
        int limit = 3)
    {
        ArgumentNullException.ThrowIfNull(logEntries);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(limit);

        return logEntries
            .Where(entry => string.Equals(entry.LogLevel, "ERROR", StringComparison.OrdinalIgnoreCase))
            .GroupBy(entry => entry.ServiceName, StringComparer.OrdinalIgnoreCase)
            .Select(group => new ErrorService
            {
                Service = group.Key,
                ErrorCount = group.Count()
            })
            .OrderByDescending(result => result.ErrorCount)
            .ThenBy(result => result.Service)
            .Take(limit);
    }

    public (string? Minute, int Count) GetBusiestMinute(
        IEnumerable<LogEntry> logEntries)
    {
        ArgumentNullException.ThrowIfNull(logEntries);

        var busiestMinute = logEntries
            .GroupBy(entry => entry.Timestamp.ToString("yyyy-MM-dd HH:mm"))
            .Select(group => new
            {
                Minute = group.Key,
                Count = group.Count()
            })
            .OrderByDescending(result => result.Count)
            .ThenBy(result => result.Minute)
            .FirstOrDefault();

        return busiestMinute is null
            ? (null, 0)
            : (busiestMinute.Minute, busiestMinute.Count);
    }
}
