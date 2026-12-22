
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

        string[] values = line
            .Split('|', 4)
            .Select(v => v.Trim())
            .ToArray();

        if (values.Length != 4)
            return false;

        if (!DateTimeOffset.TryParse(
            values[0].Trim(),
            CultureInfo.InvariantCulture,
            DateTimeStyles.AssumeUniversal,
            out var timestamp))
        {
            return false;
        }

        var logLevel = values[1];
        var serviceName = values[2];
        var message = values[3];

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