using JobAutopilot.Domain.Common;
using NetArchTest.Rules;

namespace JobAutopilot.Domain.Tests;

public class ArchitectureTests
{
    [Fact]
    public void Domain_does_not_depend_on_outer_layers()
    {
        var result = Types.InAssembly(typeof(Entity).Assembly)
            .ShouldNot()
            .HaveDependencyOnAny("JobAutopilot.Application", "JobAutopilot.Infrastructure", "JobAutopilot.Api")
            .GetResult();

        result.IsSuccessful.ShouldBeTrue();
    }
}
