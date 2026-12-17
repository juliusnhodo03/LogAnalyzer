
using System.Globalization;
using LogAnalyzer.ConsoleApp.Models;

namespace LogAnalyzer.ConsoleApp.Services;

public sealed class LogFileReader
{
    private const char Delimiter = '|';
    private const int ExpectedColumnCount = 4;

    public async Task<List<LogEntry>> ReadAsync(string filePath, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        var logEntries = new List<LogEntry>();

        await foreach (var line in File.ReadLinesAsync(filePath, cancellationToken))
        {
            if (TryParseLogEntry(line, out var logEntry))
            {
                logEntries.Add(logEntry);
            }
        }

        return logEntries;
    }

    private static bool TryParseLogEntry(string line, out LogEntry logEntry)
    {
        logEntry = default!;

        if (string.IsNullOrWhiteSpace(line))
            return false;

        var values = line.Split(Delimiter, ExpectedColumnCount);

        if (values.Length != ExpectedColumnCount)
            return false;

        if (!DateTime.TryParse(
            values[0].Trim(),
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out var timestamp))
        {
            return false;
        }

        var logLevel = values[1].Trim();
        var serviceName = values[2].Trim();
        var message = values[3].Trim();

        if (string.IsNullOrWhiteSpace(logLevel) || string.IsNullOrWhiteSpace(serviceName))
        {
            return false;
        }

        logEntry = new LogEntry
        {
            Timestamp = timestamp,
            LogLevel = logLevel,
            ServiceName = serviceName,
            Message = message
        };

        return true;
    }
}
