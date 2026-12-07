using FluentValidation;
using JobAutopilot.Domain.Jobs;
using JobAutopilot.Domain.Resumes;

namespace JobAutopilot.Application.Contracts;

public sealed class CreateResumeRequestValidator : AbstractValidator<CreateResumeRequest>
{
    public CreateResumeRequestValidator()
    {
        RuleFor(x => x.CandidateName).NotEmpty().MaximumLength(Resume.MaxNameLength);
        RuleFor(x => x.RawText).NotEmpty().MaximumLength(Resume.MaxRawTextLength);
        RuleForEach(x => x.Skills).MaximumLength(500);
    }
}

public sealed class CreateJobDescriptionRequestValidator : AbstractValidator<CreateJobDescriptionRequest>
{
    public CreateJobDescriptionRequestValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(JobDescription.MaxTitleLength);
        RuleFor(x => x.Company).NotEmpty().MaximumLength(JobDescription.MaxCompanyLength);
        RuleFor(x => x.RawText).NotEmpty().MaximumLength(JobDescription.MaxRawTextLength);
        RuleForEach(x => x.RequiredSkills).MaximumLength(500);
        RuleForEach(x => x.NiceToHaveSkills).MaximumLength(500);
    }
}

public sealed class CreateMatchReportRequestValidator : AbstractValidator<CreateMatchReportRequest>
{
    public CreateMatchReportRequestValidator()
    {
        RuleFor(x => x.ResumeId).NotEmpty();
        RuleFor(x => x.JobDescriptionId).NotEmpty();
    }
}
