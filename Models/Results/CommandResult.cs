namespace KlaxTweaker.Models.Results;

public sealed class CommandResult
{
    public bool Success { get; init; }
    public string Output { get; init; } = "";
    public string Error { get; init; } = "";
    public int ExitCode { get; init; }
    public Exception? Exception { get; init; }
    public DateTime Timestamp { get; init; } = DateTime.UtcNow;

    public static CommandResult Successful(string output, int exitCode = 0)
    {
        return new CommandResult
        {
            Success = true,
            Output = output,
            ExitCode = exitCode
        };
    }

    public static CommandResult Failed(string error, int exitCode, Exception? exception = null)
    {
        return new CommandResult
        {
            Success = false,
            Error = error,
            ExitCode = exitCode,
            Exception = exception
        };
    }
}