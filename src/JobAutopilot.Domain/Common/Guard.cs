namespace JobAutopilot.Domain.Common;

internal static class Guard
{
    public static string Required(string? value, string name, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new DomainException($"{name} is required.");
        }

        var trimmed = value.Trim();
        if (trimmed.Length > maxLength)
        {
            throw new DomainException($"{name} must be at most {maxLength} characters.");
        }

        return trimmed;
    }

    /// <summary>Trims, drops blanks and de-duplicates (case-insensitive), preserving first-seen order.</summary>
    public static List<string> CleanList(IEnumerable<string>? values, string name, int maxItems = 200, int maxItemLength = 500)
    {
        var result = new List<string>();
        if (values is null)
        {
            return result;
        }

        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var raw in values)
        {
            if (string.IsNullOrWhiteSpace(raw))
            {
                continue;
            }

            var item = raw.Trim();
            if (item.Length > maxItemLength)
            {
                throw new DomainException($"Each {name} entry must be at most {maxItemLength} characters.");
            }

            if (seen.Add(item))
            {
                result.Add(item);
            }
        }

        if (result.Count > maxItems)
        {
            throw new DomainException($"{name} must contain at most {maxItems} entries.");
        }

        return result;
    }
}
