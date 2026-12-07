using JobAutopilot.Domain.Jobs;
using JobAutopilot.Domain.Matching;
using JobAutopilot.Domain.Resumes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobAutopilot.Infrastructure.Persistence;

// String lists are backing fields (List<string>) exposed as IReadOnlyList<string>;
// EF maps them as primitive collections, stored as JSON text columns in SQLite.

internal sealed class ResumeConfiguration : IEntityTypeConfiguration<Resume>
{
    public void Configure(EntityTypeBuilder<Resume> b)
    {
        b.ToTable("Resumes");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).ValueGeneratedNever();
        b.Property(x => x.CandidateName).HasMaxLength(Resume.MaxNameLength).IsRequired();
        b.Property(x => x.RawText).HasMaxLength(Resume.MaxRawTextLength).IsRequired();
        b.PrimitiveCollection(x => x.Skills).HasField("_skills").UsePropertyAccessMode(PropertyAccessMode.Field);
        b.Property(x => x.CreatedAt);
        b.HasIndex(x => x.CreatedAt);
    }
}

internal sealed class JobDescriptionConfiguration : IEntityTypeConfiguration<JobDescription>
{
    public void Configure(EntityTypeBuilder<JobDescription> b)
    {
        b.ToTable("JobDescriptions");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).ValueGeneratedNever();
        b.Property(x => x.Title).HasMaxLength(JobDescription.MaxTitleLength).IsRequired();
        b.Property(x => x.Company).HasMaxLength(JobDescription.MaxCompanyLength).IsRequired();
        b.Property(x => x.RawText).HasMaxLength(JobDescription.MaxRawTextLength).IsRequired();
        b.PrimitiveCollection(x => x.RequiredSkills).HasField("_requiredSkills").UsePropertyAccessMode(PropertyAccessMode.Field);
        b.PrimitiveCollection(x => x.NiceToHaveSkills).HasField("_niceToHaveSkills").UsePropertyAccessMode(PropertyAccessMode.Field);
        b.HasIndex(x => x.CreatedAt);
    }
}

internal sealed class MatchReportConfiguration : IEntityTypeConfiguration<MatchReport>
{
    public void Configure(EntityTypeBuilder<MatchReport> b)
    {
        b.ToTable("MatchReports");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).ValueGeneratedNever();

        b.HasOne<Resume>().WithMany().HasForeignKey(x => x.ResumeId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne<JobDescription>().WithMany().HasForeignKey(x => x.JobDescriptionId).OnDelete(DeleteBehavior.Cascade);

        b.Property(x => x.Score)
            .HasConversion(s => s.Value, v => new MatchScore(v))
            .IsRequired();

        b.PrimitiveCollection(x => x.MatchedSkills).HasField("_matchedSkills").UsePropertyAccessMode(PropertyAccessMode.Field);
        b.PrimitiveCollection(x => x.MissingSkills).HasField("_missingSkills").UsePropertyAccessMode(PropertyAccessMode.Field);
        b.PrimitiveCollection(x => x.Strengths).HasField("_strengths").UsePropertyAccessMode(PropertyAccessMode.Field);
        b.PrimitiveCollection(x => x.Gaps).HasField("_gaps").UsePropertyAccessMode(PropertyAccessMode.Field);
        b.PrimitiveCollection(x => x.Recommendations).HasField("_recommendations").UsePropertyAccessMode(PropertyAccessMode.Field);

        b.Property(x => x.Summary).HasMaxLength(MatchReport.MaxSummaryLength).IsRequired();
        b.Property(x => x.ModelId).HasMaxLength(MatchReport.MaxModelIdLength).IsRequired();
        b.HasIndex(x => new { x.ResumeId, x.CreatedAt });
    }
}
