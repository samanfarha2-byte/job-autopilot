using JobAutopilot.Application.Abstractions;
using JobAutopilot.Domain.Jobs;
using JobAutopilot.Domain.Matching;
using JobAutopilot.Domain.Resumes;
using Microsoft.EntityFrameworkCore;

namespace JobAutopilot.Infrastructure.Persistence;

internal sealed class ResumeRepository(AppDbContext db) : IResumeRepository
{
    public Task<Resume?> GetAsync(Guid id, CancellationToken cancellationToken = default) =>
        db.Resumes.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Resume>> ListAsync(CancellationToken cancellationToken = default) =>
        await db.Resumes.AsNoTracking().OrderByDescending(x => x.CreatedAt).ToListAsync(cancellationToken);

    public void Add(Resume resume) => db.Resumes.Add(resume);
}

internal sealed class JobDescriptionRepository(AppDbContext db) : IJobDescriptionRepository
{
    public Task<JobDescription?> GetAsync(Guid id, CancellationToken cancellationToken = default) =>
        db.JobDescriptions.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<IReadOnlyList<JobDescription>> ListAsync(CancellationToken cancellationToken = default) =>
        await db.JobDescriptions.AsNoTracking().OrderByDescending(x => x.CreatedAt).ToListAsync(cancellationToken);

    public void Add(JobDescription job) => db.JobDescriptions.Add(job);
}

internal sealed class MatchReportRepository(AppDbContext db) : IMatchReportRepository
{
    public Task<MatchReport?> GetAsync(Guid id, CancellationToken cancellationToken = default) =>
        db.MatchReports.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<IReadOnlyList<MatchReport>> ListByResumeAsync(Guid resumeId, CancellationToken cancellationToken = default) =>
        await db.MatchReports.AsNoTracking()
            .Where(x => x.ResumeId == resumeId)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync(cancellationToken);

    public void Add(MatchReport report) => db.MatchReports.Add(report);
}
