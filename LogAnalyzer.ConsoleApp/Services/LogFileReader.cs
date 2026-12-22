
using System.Globalization;
using System.Runtime.CompilerServices;
using LogAnalyzer.ConsoleApp.Models;

namespace LogAnalyzer.ConsoleApp.Services;

public sealed class LogFileReader
{
    private const char Delimiter = '|';
    private const int ExpectedColumnCount = 4;

    public async IAsyncEnumerable<LogEntry> ReadAsync(
        string filePath,
        [EnumeratorCancellation]
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        await foreach (var line in File.ReadLinesAsync(
            filePath,
            cancellationToken))
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (string.IsNullOrWhiteSpace(line))
                continue;

            //if (!TryParse(line, out LogEntry entry))
            //    continue;

            if (!LogEntry.TryGetValue(line, out LogEntry entry))
                continue;

            yield return entry;
        }
    }

    private static bool TryParse(
        string line,
        out LogEntry entry)
    {
        entry = default!;

        var values = line.Split(Delimiter, 4);

        if (values.Length != ExpectedColumnCount)
            return false;

        if (!DateTimeOffset.TryParse(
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
