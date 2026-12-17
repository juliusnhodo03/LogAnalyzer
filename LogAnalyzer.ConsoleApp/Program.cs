
using LogAnalyzer.ConsoleApp.Models;
using LogAnalyzer.ConsoleApp.Services;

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
    var logEntries = await reader.ReadAsync(filePath);

    if (logEntries.Count == 0)
    {
        Console.WriteLine("No valid log entries found.");
        return;
    }

    var logLevelCounts = analyzer.GetCountOfEntriesPerLogLevel(logEntries);
    var topErrorServices = analyzer.GetTopErrorServices(logEntries);
    var busiestMinute = analyzer.GetBusiestMinute(logEntries);

    DisplayLogLevelCounts(logLevelCounts);
    DisplayTopErrorServices(topErrorServices);
    DisplayBusiestMinute(busiestMinute);
}
catch (IOException exception)
{
    Console.Error.WriteLine($"Unable to read log file: {exception.Message}");
}
catch (UnauthorizedAccessException exception)
{
    Console.Error.WriteLine($"Access denied: {exception.Message}");
}

static void DisplayLogLevelCounts(
    IEnumerable<LogLevelCount> logLevelCounts)
{
    Console.WriteLine("\nLOG LEVEL COUNTS");
    Console.WriteLine("----------------");

    Console.WriteLine("{0,-20}{1,10}", "Log Level", "Count");

    foreach (var item in logLevelCounts)
    {
        Console.WriteLine("{0,-20}{1,10}", item.LogLevel, item.Count);
    }
}

static void DisplayTopErrorServices(
    IEnumerable<ErrorService> errorServices)
{
    Console.WriteLine("\nTOP 3 ERROR SERVICES");
    Console.WriteLine("--------------------");

    Console.WriteLine("{0,-25}{1,10}", "Service", "Errors");

    foreach (var service in errorServices)
    {
        Console.WriteLine(
            "{0,-25}{1,10}",
            service.Service,
            service.ErrorCount);
    }
}

static void DisplayBusiestMinute((string Minute, int Count) busiestMinute)
{
    Console.WriteLine("\nBUSIEST MINUTE");
    Console.WriteLine("--------------");

    if (busiestMinute.Minute is null)
    {
        Console.WriteLine("No log entries available.");
        return;
    }

    Console.WriteLine(
        $"{busiestMinute.Minute} ({busiestMinute.Count} entries)");
}

