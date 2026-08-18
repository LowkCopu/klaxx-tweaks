using KlaxTweaker.Models.Results;

namespace KlaxTweaker.Models;

public enum TweakRisk
{
    Safe,
    Advanced,
    Experimental
}

public enum TweakCategory
{
    Gaming,
    Performance,
    Input,
    Network,
    Windows,
    Debloat,
    Advanced
}

public sealed class Tweak
{
    public string Id { get; init; } = "";
    public string Name { get; init; } = "";
    public string Description { get; init; } = "";

    public TweakCategory Category { get; init; }
    public TweakRisk Risk { get; init; }

    public Func<TweakResult>? ApplyAction { get; init; }
    public Func<TweakResult>? RestoreAction { get; init; }

    public bool Applied { get; set; }

    public TweakResult Apply()
    {
        try
        {
            var result = ApplyAction?.Invoke() ?? TweakResult.Failed("No apply action defined.", null, Id, Name);
            if (result.Success)
            {
                Applied = true;
            }
            return result;
        }
        catch (Exception ex)
        {
            return TweakResult.Failed($"Exception during apply: {ex.Message}", ex, Id, Name);
        }
    }

    public TweakResult Restore()
    {
        try
        {
            var result = RestoreAction?.Invoke() ?? TweakResult.Failed("No restore action defined.", null, Id, Name);
            if (result.Success)
            {
                Applied = false;
            }
            return result;
        }
        catch (Exception ex)
        {
            return TweakResult.Failed($"Exception during restore: {ex.Message}", ex, Id, Name);
        }
    }
}