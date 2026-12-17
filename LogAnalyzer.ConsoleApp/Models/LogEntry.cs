namespace LogAnalyzer.ConsoleApp.Models;

public sealed class LogEntry
{
    public DateTime Timestamp { get; init; }
    public string LogLevel { get; init; } = string.Empty;
    public string ServiceName { get; init; } = string.Empty;
    public string Message { get; init; } = string.Empty;
}