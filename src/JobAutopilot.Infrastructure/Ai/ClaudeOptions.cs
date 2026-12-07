namespace JobAutopilot.Infrastructure.Ai;

public sealed class ClaudeOptions
{
    public const string SectionName = "Claude";

    public string Model { get; set; } = "claude-opus-5-5";

    public int MaxTokens { get; set; } = 16_000;

    /// <summary>low | medium | high | xhigh | max. Claude Opus 5.5 defaults to medium, so set it explicitly.</summary>
    public string Effort { get; set; } = "high";

    /// <summary>Re-serve refused requests on a recommended fallback model (server-side, beta).</summary>
    public bool EnableRefusalFallback { get; set; } = true;
}
