using System.Text.Json;
using Anthropic;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Messages;
using JobAutopilot.Application.Abstractions;
using JobAutopilot.Application.Common;
using JobAutopilot.Domain.Jobs;
using JobAutopilot.Domain.Resumes;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace JobAutopilot.Infrastructure.Ai;

/// <summary>
/// <see cref="IMatchAnalyzer"/> backed by the Claude Messages API (beta endpoint, for server-side refusal fallbacks),
/// using structured outputs so the response is guaranteed to match <see cref="MatchPrompt.Schema"/>.
/// </summary>
internal sealed class ClaudeMatchAnalyzer(
    AnthropicClient client,
    IOptions<ClaudeOptions> options,
    ILogger<ClaudeMatchAnalyzer> logger) : IMatchAnalyzer
{
    private const string FallbackBeta = "server-side-fallback-2026-07-01";

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task<Result<MatchAnalysis>> AnalyzeAsync(
        Resume resume, JobDescription job, CancellationToken cancellationToken = default)
    {
        var o = options.Value;

        var request = new MessageCreateParams
        {
            Model = o.Model,
            MaxTokens = o.MaxTokens,
            System = new List<BetaTextBlockParam>
            {
                new() { Text = MatchPrompt.System, CacheControl = new BetaCacheControlEphemeral() },
            },
            OutputConfig = new BetaOutputConfig
            {
                Effort = ParseEffort(o.Effort),
                Format = new BetaJsonOutputFormat { Schema = MatchPrompt.Schema() },
            },
            Messages = [new BetaUserMessageParam { Content = MatchPrompt.User(resume, job) }],
        };

        if (o.EnableRefusalFallback)
        {
            request = request with { Betas = [FallbackBeta], Fallbacks = new Default() };
        }

        BetaMessage response;
        try
        {
            response = await client.Beta.Messages.Create(request, cancellationToken);
        }
        catch (AnthropicRateLimitException ex)
        {
            logger.LogWarning(ex, "Claude rate limit hit");
            return Error.AnalyzerFailure("analyzer.rate_limited", "The AI service is rate limited. Try again shortly.");
        }
        catch (AnthropicApiException ex)
        {
            logger.LogError(ex, "Claude API call failed");
            return Error.AnalyzerFailure("analyzer.api_error", "The AI service returned an error.");
        }

        var stopReason = response.StopReason?.ToString();
        if (stopReason == "refusal")
        {
            logger.LogWarning("Claude refused the match request: {Details}", response.StopDetails);
            return Error.AnalyzerFailure("analyzer.refused", "The AI declined to analyze this resume and job description.");
        }

        if (stopReason == "max_tokens")
        {
            return Error.AnalyzerFailure("analyzer.truncated", "The AI response was cut off before it finished.");
        }

        var json = string.Concat(response.Content
            .Select(b => b.TryPickText(out var text) ? text.Text : null)
            .Where(t => t is not null));

        MatchOutput? output;
        try
        {
            output = JsonSerializer.Deserialize<MatchOutput>(json, JsonOptions);
        }
        catch (JsonException ex)
        {
            logger.LogError(ex, "Claude returned JSON that does not match the schema");
            output = null;
        }

        if (output is null)
        {
            return Error.AnalyzerFailure("analyzer.invalid_output", "The AI response could not be parsed.");
        }

        return new MatchAnalysis(
            output.Score,
            output.MatchedSkills ?? [],
            output.MissingSkills ?? [],
            output.Strengths ?? [],
            output.Gaps ?? [],
            output.Recommendations ?? [],
            output.Summary ?? string.Empty,
            response.Model.ToString() ?? o.Model);
    }

    private static Effort ParseEffort(string value) => value.Trim().ToLowerInvariant() switch
    {
        "low" => Effort.Low,
        "medium" => Effort.Medium,
        "xhigh" => Effort.Xhigh,
        "max" => Effort.Max,
        _ => Effort.High,
    };

    private sealed record MatchOutput(
        int Score,
        List<string>? MatchedSkills,
        List<string>? MissingSkills,
        List<string>? Strengths,
        List<string>? Gaps,
        List<string>? Recommendations,
        string? Summary);
}
