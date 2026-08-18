namespace KlaxTweaker.Models.Results;

public sealed class TweakResult
{
    public bool Success { get; init; }
    public string Message { get; init; } = "";
    public Exception? Exception { get; init; }
    public string? TweakId { get; init; }
    public string? TweakName { get; init; }
    public DateTime Timestamp { get; init; } = DateTime.UtcNow;

    public static TweakResult Successful(string message, string? tweakId = null, string? tweakName = null)
    {
        return new TweakResult
        {
            Success = true,
            Message = message,
            TweakId = tweakId,
            TweakName = tweakName
        };
    }

    public static TweakResult Failed(string message, Exception? exception = null, string? tweakId = null, string? tweakName = null)
    {
        return new TweakResult
        {
            Success = false,
            Message = message,
            Exception = exception,
            TweakId = tweakId,
            TweakName = tweakName
        };
    }
}