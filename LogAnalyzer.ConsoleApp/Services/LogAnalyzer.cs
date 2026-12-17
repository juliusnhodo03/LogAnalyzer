
using LogAnalyzer.ConsoleApp.Models;

namespace LogAnalyzer.ConsoleApp.Services;

public sealed class LogAnalyzer
{
    public IEnumerable<LogLevelCount> GetCountOfEntriesPerLogLevel(
        IEnumerable<LogEntry> entries)
    {
        ArgumentNullException.ThrowIfNull(entries);

        return entries
            .GroupBy(
                entry => entry.LogLevel,
                StringComparer.OrdinalIgnoreCase)
            .Select(group => new LogLevelCount(
                group.Key,
                group.Count()))
            .OrderByDescending(result => result.Count);
    }

    public IEnumerable<ErrorService> GetTopErrorServices(
        IEnumerable<LogEntry> entries,
        int top = 3)
    {
        ArgumentNullException.ThrowIfNull(entries);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(top);

        return entries
            .Where(entry => string.Equals(
                entry.LogLevel,
                "ERROR",
                StringComparison.OrdinalIgnoreCase))
            .GroupBy(
                entry => entry.ServiceName,
                StringComparer.OrdinalIgnoreCase)
            .Select(group => new ErrorService(
                group.Key,
                group.Count()))
            .OrderByDescending(result => result.ErrorCount)
            .ThenBy(result => result.Service)
            .Take(top);
    }

    public (DateTimeOffset? Minute, int Count) GetBusiestMinute(
        IEnumerable<LogEntry> entries)
    {
        ArgumentNullException.ThrowIfNull(entries);

        var busiestMinute = entries
            .GroupBy(entry => new DateTimeOffset(
                entry.Timestamp.Year,
                entry.Timestamp.Month,
                entry.Timestamp.Day,
                entry.Timestamp.Hour,
                entry.Timestamp.Minute,
                0,
                entry.Timestamp.Offset))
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
