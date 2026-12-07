using JobAutopilot.Application.Abstractions;
using JobAutopilot.Domain.Jobs;
using JobAutopilot.Domain.Matching;
using JobAutopilot.Domain.Resumes;
using Microsoft.EntityFrameworkCore;

namespace JobAutopilot.Infrastructure.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options), IUnitOfWork
{
    public DbSet<Resume> Resumes => Set<Resume>();

    public DbSet<JobDescription> JobDescriptions => Set<JobDescription>();

    public DbSet<MatchReport> MatchReports => Set<MatchReport>();

    async Task IUnitOfWork.SaveChangesAsync(CancellationToken cancellationToken) =>
        await SaveChangesAsync(cancellationToken);

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        // SQLite cannot ORDER BY DateTimeOffset natively; store as UTC ticks so sorting works in SQL.
        configurationBuilder.Properties<DateTimeOffset>().HaveConversion<DateTimeOffsetToUtcTicksConverter>();
    }
}
