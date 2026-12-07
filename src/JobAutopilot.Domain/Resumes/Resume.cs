using JobAutopilot.Domain.Common;

namespace JobAutopilot.Domain.Resumes;

public sealed class Resume : Entity
{
    public const int MaxNameLength = 200;
    public const int MaxRawTextLength = 100_000;

    private List<string> _skills = [];

    private Resume(Guid id) : base(id)
    {
    }

    public string CandidateName { get; private set; } = string.Empty;

    public string RawText { get; private set; } = string.Empty;

    public IReadOnlyList<string> Skills => _skills;

    public DateTimeOffset CreatedAt { get; private set; }

    public static Resume Create(string candidateName, string rawText, IEnumerable<string>? skills, DateTimeOffset createdAt) =>
        new(Guid.NewGuid())
        {
            CandidateName = Guard.Required(candidateName, nameof(CandidateName), MaxNameLength),
            RawText = Guard.Required(rawText, nameof(RawText), MaxRawTextLength),
            _skills = Guard.CleanList(skills, nameof(Skills)),
            CreatedAt = createdAt,
        };
}
