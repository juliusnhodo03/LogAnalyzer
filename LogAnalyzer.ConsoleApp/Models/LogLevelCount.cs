namespace LogAnalyzer.ConsoleApp.Models;

public sealed class LogLevelCount
{
    public string LogLevel { get; init; } = string.Empty;
    public int Count { get; init; }
}