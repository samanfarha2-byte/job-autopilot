using JobAutopilot.Domain.Jobs;
using JobAutopilot.Domain.Matching;
using JobAutopilot.Domain.Resumes;

namespace JobAutopilot.Application.Contracts;

public sealed record CreateResumeRequest(string CandidateName, string RawText, IReadOnlyList<string>? Skills);

public sealed record ResumeDto(Guid Id, string CandidateName, string RawText, IReadOnlyList<string> Skills, DateTimeOffset CreatedAt)
{
    public static ResumeDto From(Resume r) => new(r.Id, r.CandidateName, r.RawText, r.Skills, r.CreatedAt);
}

public sealed record CreateJobDescriptionRequest(
    string Title,
    string Company,
    string RawText,
    IReadOnlyList<string>? RequiredSkills,
    IReadOnlyList<string>? NiceToHaveSkills);

public sealed record JobDescriptionDto(
    Guid Id,
    string Title,
    string Company,
    string RawText,
    IReadOnlyList<string> RequiredSkills,
    IReadOnlyList<string> NiceToHaveSkills,
    DateTimeOffset CreatedAt)
{
    public static JobDescriptionDto From(JobDescription j) =>
        new(j.Id, j.Title, j.Company, j.RawText, j.RequiredSkills, j.NiceToHaveSkills, j.CreatedAt);
}

public sealed record CreateMatchReportRequest(Guid ResumeId, Guid JobDescriptionId);

public sealed record MatchReportDto(
    Guid Id,
    Guid ResumeId,
    Guid JobDescriptionId,
    int Score,
    IReadOnlyList<string> MatchedSkills,
    IReadOnlyList<string> MissingSkills,
    IReadOnlyList<string> Strengths,
    IReadOnlyList<string> Gaps,
    IReadOnlyList<string> Recommendations,
    string Summary,
    string ModelId,
    DateTimeOffset CreatedAt)
{
    public static MatchReportDto From(MatchReport m) => new(
        m.Id, m.ResumeId, m.JobDescriptionId, m.Score.Value,
        m.MatchedSkills, m.MissingSkills, m.Strengths, m.Gaps, m.Recommendations,
        m.Summary, m.ModelId, m.CreatedAt);
}
