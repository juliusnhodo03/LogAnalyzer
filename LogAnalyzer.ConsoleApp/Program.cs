
using LogAnalyzer.ConsoleApp.Models;
using LogAnalyzer.ConsoleApp.Services;

var cancellationTokenSource = new CancellationTokenSource();

Console.CancelKeyPress += (_, eventArgs) =>
{
    eventArgs.Cancel = true;
    cancellationTokenSource.Cancel();
};

var cancellationToken = cancellationTokenSource.Token;

var filePath = Path.Combine(
    AppContext.BaseDirectory,
    "Files",
    "Logs.log");

if (!File.Exists(filePath))
{
    Console.Error.WriteLine($"Log file not found: {filePath}");
    return;
}

var reader = new LogFileReader();
var analyzer = new LogAnalyzer.ConsoleApp.Services.LogAnalyzer();

try
{
    var logEntries = new List<LogEntry>();

    await foreach (var entry in reader.ReadAsync(
        filePath,
        cancellationToken))
    {
        logEntries.Add(entry);
    }

    var levelCounts = analyzer.GetCountOfEntriesPerLogLevel(logEntries);
    var topErrorServices = analyzer.GetTopErrorServices(logEntries);
    var busiestMinute = analyzer.GetBusiestMinute(logEntries);

    Console.WriteLine("\nLOG LEVEL COUNTS");
    Console.WriteLine("----------------");

    Console.WriteLine("Log Level\tCount");

    foreach (var item in levelCounts)
    {
        Console.WriteLine($"{item.LogLevel,-15}{item.Count}");
    }

    Console.WriteLine("\nTOP 3 ERROR SERVICES");
    Console.WriteLine("--------------------");

    Console.WriteLine("Service\t\tError Count");

    foreach (var service in topErrorServices)
    {
        Console.WriteLine($"{service.Service,-20}{service.ErrorCount}");
    }

    Console.WriteLine("\nBUSIEST MINUTE");
    Console.WriteLine("--------------");

    Console.WriteLine(
        busiestMinute.Minute is null
            ? "No log entries available."
            : $"{busiestMinute.Minute:yyyy-MM-dd HH:mm} " +
              $"({busiestMinute.Count} entries)");
}
catch (OperationCanceledException)
{
    Console.WriteLine("\nLog analysis cancelled.");
}
catch (IOException exception)
{
    Console.Error.WriteLine($"Unable to read log file: {exception.Message}");
}
