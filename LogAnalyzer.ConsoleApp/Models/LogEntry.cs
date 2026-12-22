
using System.Globalization;

namespace LogAnalyzer.ConsoleApp.Models;

public sealed record LogEntry(
    DateTimeOffset Timestamp,
    string LogLevel,
    string ServiceName,
    string Message)
{
    internal static bool TryGetValue(string line, out LogEntry entry)
    {
        entry = default!;

        var values = line.Split('|', 4);

        if (values.Length != 4)
            return false;

        if (!DateTime.TryParse(
            values[0].Trim(),
            CultureInfo.InvariantCulture,
            DateTimeStyles.AssumeUniversal,
            out var timestamp))
        {
            return false;
        }

        var logLevel = values[1].Trim();
        var serviceName = values[2].Trim();
        var message = values[3].Trim();

        if (string.IsNullOrWhiteSpace(logLevel) ||
            string.IsNullOrWhiteSpace(serviceName))
        {
            return false;
        }

        entry = new LogEntry(
            timestamp,
            logLevel,
            serviceName,
            message);

        return true;
    }
}