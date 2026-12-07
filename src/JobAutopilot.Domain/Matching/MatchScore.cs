using JobAutopilot.Domain.Common;

namespace JobAutopilot.Domain.Matching;

/// <summary>Overall fit between a resume and a job, from 0 (no fit) to 100 (perfect fit).</summary>
public readonly record struct MatchScore
{
    public const int Min = 0;
    public const int Max = 100;

    public MatchScore(int value)
    {
        if (value is < Min or > Max)
        {
            throw new DomainException($"Match score must be between {Min} and {Max}, but was {value}.");
        }

        Value = value;
    }

    public int Value { get; }

    public override string ToString() => Value.ToString(System.Globalization.CultureInfo.InvariantCulture);
}
