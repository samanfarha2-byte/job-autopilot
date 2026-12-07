using JobAutopilot.Domain.Common;

namespace JobAutopilot.Domain.Jobs;

public sealed class JobDescription : Entity
{
    public const int MaxTitleLength = 200;
    public const int MaxCompanyLength = 200;
    public const int MaxRawTextLength = 100_000;

    private List<string> _requiredSkills = [];
    private List<string> _niceToHaveSkills = [];

    private JobDescription(Guid id) : base(id)
    {
    }

    public string Title { get; private set; } = string.Empty;

    public string Company { get; private set; } = string.Empty;

    public string RawText { get; private set; } = string.Empty;

    public IReadOnlyList<string> RequiredSkills => _requiredSkills;

    public IReadOnlyList<string> NiceToHaveSkills => _niceToHaveSkills;

    public DateTimeOffset CreatedAt { get; private set; }

    public static JobDescription Create(
        string title,
        string company,
        string rawText,
        IEnumerable<string>? requiredSkills,
        IEnumerable<string>? niceToHaveSkills,
        DateTimeOffset createdAt) =>
        new(Guid.NewGuid())
        {
            Title = Guard.Required(title, nameof(Title), MaxTitleLength),
            Company = Guard.Required(company, nameof(Company), MaxCompanyLength),
            RawText = Guard.Required(rawText, nameof(RawText), MaxRawTextLength),
            _requiredSkills = Guard.CleanList(requiredSkills, nameof(RequiredSkills)),
            _niceToHaveSkills = Guard.CleanList(niceToHaveSkills, nameof(NiceToHaveSkills)),
            CreatedAt = createdAt,
        };
}
