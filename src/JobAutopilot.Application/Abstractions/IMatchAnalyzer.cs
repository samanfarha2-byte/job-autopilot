using JobAutopilot.Application.Common;
using JobAutopilot.Domain.Jobs;
using JobAutopilot.Domain.Resumes;

namespace JobAutopilot.Application.Abstractions;

/// <summary>Port for the AI that compares a resume with a job description.</summary>
public interface IMatchAnalyzer
{
    Task<Result<MatchAnalysis>> AnalyzeAsync(Resume resume, JobDescription job, CancellationToken cancellationToken = default);
}

/// <summary>The analyzer's raw verdict, before it becomes a <c>MatchReport</c>.</summary>
public sealed record MatchAnalysis(
    int Score,
    IReadOnlyList<string> MatchedSkills,
    IReadOnlyList<string> MissingSkills,
    IReadOnlyList<string> Strengths,
    IReadOnlyList<string> Gaps,
    IReadOnlyList<string> Recommendations,
    string Summary,
    string ModelId);
