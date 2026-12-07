namespace JobAutopilot.Application.Common;

public static class Errors
{
    public static Error ResumeNotFound(Guid id) => Error.NotFound("resume.not_found", $"Resume '{id}' was not found.");

    public static Error JobNotFound(Guid id) => Error.NotFound("job.not_found", $"Job description '{id}' was not found.");

    public static Error MatchReportNotFound(Guid id) =>
        Error.NotFound("match_report.not_found", $"Match report '{id}' was not found.");
}
