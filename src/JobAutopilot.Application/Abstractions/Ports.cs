using JobAutopilot.Domain.Jobs;
using JobAutopilot.Domain.Matching;
using JobAutopilot.Domain.Resumes;

namespace JobAutopilot.Application.Abstractions;

public interface IClock
{
    DateTimeOffset UtcNow { get; }
}

public interface IUnitOfWork
{
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}

public interface IResumeRepository
{
    Task<Resume?> GetAsync(Guid id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Resume>> ListAsync(CancellationToken cancellationToken = default);

    void Add(Resume resume);
}

public interface IJobDescriptionRepository
{
    Task<JobDescription?> GetAsync(Guid id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<JobDescription>> ListAsync(CancellationToken cancellationToken = default);

    void Add(JobDescription job);
}

public interface IMatchReportRepository
{
    Task<MatchReport?> GetAsync(Guid id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<MatchReport>> ListByResumeAsync(Guid resumeId, CancellationToken cancellationToken = default);

    void Add(MatchReport report);
}
