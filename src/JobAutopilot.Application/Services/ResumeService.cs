using JobAutopilot.Application.Abstractions;
using JobAutopilot.Application.Common;
using JobAutopilot.Application.Contracts;
using JobAutopilot.Domain.Resumes;

namespace JobAutopilot.Application.Services;

public sealed class ResumeService(IResumeRepository resumes, IUnitOfWork unitOfWork, IClock clock)
{
    public async Task<ResumeDto> CreateAsync(CreateResumeRequest request, CancellationToken cancellationToken = default)
    {
        var resume = Resume.Create(request.CandidateName, request.RawText, request.Skills, clock.UtcNow);
        resumes.Add(resume);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return ResumeDto.From(resume);
    }

    public async Task<Result<ResumeDto>> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var resume = await resumes.GetAsync(id, cancellationToken);
        return resume is null ? Errors.ResumeNotFound(id) : ResumeDto.From(resume);
    }

    public async Task<IReadOnlyList<ResumeDto>> ListAsync(CancellationToken cancellationToken = default) =>
        (await resumes.ListAsync(cancellationToken)).Select(ResumeDto.From).ToList();
}
