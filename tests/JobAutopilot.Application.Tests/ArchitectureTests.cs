using NetArchTest.Rules;

namespace JobAutopilot.Application.Tests;

public class ArchitectureTests
{
    [Fact]
    public void Application_does_not_depend_on_infrastructure_or_api()
    {
        var result = Types.InAssembly(typeof(DependencyInjection).Assembly)
            .ShouldNot()
            .HaveDependencyOnAny("JobAutopilot.Infrastructure", "JobAutopilot.Api")
            .GetResult();

        result.IsSuccessful.ShouldBeTrue();
    }
}
