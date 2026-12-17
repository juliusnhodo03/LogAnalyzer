
namespace LogAnalyzer.ConsoleApp.Models;

public sealed record LogEntry(
    DateTimeOffset Timestamp,
    string LogLevel,
    string ServiceName,
    string Message);
