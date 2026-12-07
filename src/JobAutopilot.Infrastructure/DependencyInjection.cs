using Anthropic;
using JobAutopilot.Application.Abstractions;
using JobAutopilot.Infrastructure.Ai;
using JobAutopilot.Infrastructure.Persistence;
using JobAutopilot.Infrastructure.Time;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace JobAutopilot.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Default") ?? "Data Source=jobautopilot.db";
        services.AddDbContext<AppDbContext>(o => o.UseSqlite(connectionString));
        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<AppDbContext>());
        services.AddScoped<IResumeRepository, ResumeRepository>();
        services.AddScoped<IJobDescriptionRepository, JobDescriptionRepository>();
        services.AddScoped<IMatchReportRepository, MatchReportRepository>();

        services.AddSingleton(TimeProvider.System);
        services.AddSingleton<IClock, SystemClock>();

        services.AddOptions<ClaudeOptions>().Bind(configuration.GetSection(ClaudeOptions.SectionName));

        // Claude:ApiKey (user-secrets / environment) wins. Otherwise the zero-arg client resolves
        // ANTHROPIC_API_KEY, or the profile from `ant auth login`.
        // Created lazily so the app (and tests that swap the analyzer) start without credentials.
        services.AddSingleton(sp =>
        {
            var apiKey = sp.GetRequiredService<IOptions<ClaudeOptions>>().Value.ApiKey;
            return string.IsNullOrWhiteSpace(apiKey)
                ? new AnthropicClient()
                : new AnthropicClient { ApiKey = apiKey };
        });
        services.AddScoped<IMatchAnalyzer, ClaudeMatchAnalyzer>();

        return services;
    }
}
