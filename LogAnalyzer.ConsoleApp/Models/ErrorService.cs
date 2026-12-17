namespace LogAnalyzer.ConsoleApp.Models;

public sealed class ErrorService
{
    public string Service { get; init; } = string.Empty;
    public int ErrorCount { get; init; }
}