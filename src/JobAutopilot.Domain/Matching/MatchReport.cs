using JobAutopilot.Domain.Common;
using JobAutopilot.Domain.Jobs;
using JobAutopilot.Domain.Resumes;

namespace JobAutopilot.Domain.Matching;

public sealed class MatchReport : Entity
{
    public const int MaxSummaryLength = 10_000;
    public const int MaxModelIdLength = 100;

    private List<string> _matchedSkills = [];
    private List<string> _missingSkills = [];
    private List<string> _strengths = [];
    private List<string> _gaps = [];
    private List<string> _recommendations = [];

    private MatchReport(Guid id) : base(id)
    {
    }

    public Guid ResumeId { get; private set; }

    public Guid JobDescriptionId { get; private set; }

    public MatchScore Score { get; private set; }

    public IReadOnlyList<string> MatchedSkills => _matchedSkills;

    public IReadOnlyList<string> MissingSkills => _missingSkills;

    public IReadOnlyList<string> Strengths => _strengths;

    public IReadOnlyList<string> Gaps => _gaps;

    public IReadOnlyList<string> Recommendations => _recommendations;

    public string Summary { get; private set; } = string.Empty;

    /// <summary>The model that produced the analysis, for traceability and evals.</summary>
    public string ModelId { get; private set; } = string.Empty;

    public DateTimeOffset CreatedAt { get; private set; }

    public static MatchReport Create(
        Resume resume,
        JobDescription job,
        MatchScore score,
        IEnumerable<string>? matchedSkills,
        IEnumerable<string>? missingSkills,
        IEnumerable<string>? strengths,
        IEnumerable<string>? gaps,
        IEnumerable<string>? recommendations,
        string summary,
        string modelId,
        DateTimeOffset createdAt)
    {
        ArgumentNullException.ThrowIfNull(resume);
        ArgumentNullException.ThrowIfNull(job);

        return new MatchReport(Guid.NewGuid())
        {
            ResumeId = resume.Id,
            JobDescriptionId = job.Id,
            Score = score,
            _matchedSkills = Guard.CleanList(matchedSkills, nameof(MatchedSkills)),
            _missingSkills = Guard.CleanList(missingSkills, nameof(MissingSkills)),
            _strengths = Guard.CleanList(strengths, nameof(Strengths), maxItemLength: 2_000),
            _gaps = Guard.CleanList(gaps, nameof(Gaps), maxItemLength: 2_000),
            _recommendations = Guard.CleanList(recommendations, nameof(Recommendations), maxItemLength: 2_000),
            Summary = Guard.Required(summary, nameof(Summary), MaxSummaryLength),
            ModelId = Guard.Required(modelId, nameof(ModelId), MaxModelIdLength),
            CreatedAt = createdAt,
        };
    }
}
