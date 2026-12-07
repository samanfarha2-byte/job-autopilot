using JobAutopilot.Application.Abstractions;
using JobAutopilot.Application.Common;
using JobAutopilot.Application.Contracts;
using JobAutopilot.Domain.Jobs;

namespace JobAutopilot.Application.Services;

public sealed class JobDescriptionService(IJobDescriptionRepository jobs, IUnitOfWork unitOfWork, IClock clock)
{
    public async Task<JobDescriptionDto> CreateAsync(CreateJobDescriptionRequest request, CancellationToken cancellationToken = default)
    {
        var job = JobDescription.Create(
            request.Title, request.Company, request.RawText, request.RequiredSkills, request.NiceToHaveSkills, clock.UtcNow);
        jobs.Add(job);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return JobDescriptionDto.From(job);
    }

    public async Task<Result<JobDescriptionDto>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var job = await jobs.GetAsync(id, cancellationToken);
        return job is null ? Errors.JobNotFound(id) : JobDescriptionDto.From(job);
    }

    public async Task<IReadOnlyList<JobDescriptionDto>> ListAsync(CancellationToken cancellationToken = default) =>
        (await jobs.ListAsync(cancellationToken)).Select(JobDescriptionDto.From).ToList();
}
