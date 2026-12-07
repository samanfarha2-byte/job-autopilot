using FluentValidation;
using JobAutopilot.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace JobAutopilot.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ResumeService>();
        services.AddScoped<JobDescriptionService>();
        services.AddScoped<MatchService>();
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly, includeInternalTypes: false);
        return services;
    }
}
