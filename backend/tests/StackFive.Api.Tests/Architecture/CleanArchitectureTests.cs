using Microsoft.AspNetCore.Mvc;
using StackFive.Api.Controllers;
using StackFive.Application;
using StackFive.Domain.Common;
using Xunit;

namespace StackFive.Api.Tests.Architecture;

public sealed class CleanArchitectureTests
{
    [Fact]
    public void Domain_ShouldNotReferenceOuterLayersOrFrameworks()
    {
        var references = typeof(Entity).Assembly
            .GetReferencedAssemblies()
            .Select(a => a.Name)
            .ToArray();

        Assert.DoesNotContain("StackFive.Application", references);
        Assert.DoesNotContain("StackFive.Infrastructure", references);
        Assert.DoesNotContain("StackFive.Api", references);
        Assert.DoesNotContain("MediatR", references);
        Assert.DoesNotContain("FluentValidation", references);
        Assert.DoesNotContain(references, name => name is not null && name.StartsWith("Microsoft.EntityFrameworkCore", StringComparison.Ordinal));
    }

    [Fact]
    public void Application_ShouldNotReferenceInfrastructureApiOrEfCore()
    {
        var references = typeof(DependencyInjection).Assembly
            .GetReferencedAssemblies()
            .Select(a => a.Name)
            .ToArray();

        Assert.DoesNotContain("StackFive.Infrastructure", references);
        Assert.DoesNotContain("StackFive.Api", references);
        Assert.DoesNotContain(references, name => name is not null && name.StartsWith("Microsoft.EntityFrameworkCore", StringComparison.Ordinal));
    }

    [Fact]
    public void ApiControllers_ShouldNotDependDirectlyOnInfrastructure()
    {
        var controllers = typeof(HealthController).Assembly
            .GetTypes()
            .Where(t => !t.IsAbstract && typeof(ControllerBase).IsAssignableFrom(t));

        foreach (var controller in controllers)
        {
            var constructorParams = controller
                .GetConstructors()
                .SelectMany(c => c.GetParameters())
                .Select(p => p.ParameterType.Namespace ?? string.Empty);

            Assert.DoesNotContain(
                constructorParams,
                ns => ns.StartsWith("StackFive.Infrastructure", StringComparison.Ordinal));
        }
    }
}
