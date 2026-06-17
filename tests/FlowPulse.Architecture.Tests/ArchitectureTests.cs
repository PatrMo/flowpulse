using FluentAssertions;
using NetArchTest.Rules;

namespace FlowPulse.Architecture.Tests;

public class ArchitectureTests
{
    private const string DomainAssembly = "FlowPulse.Domain";
    private const string ApplicationAssembly = "FlowPulse.Application";
    private const string InfrastructureAssembly = "FlowPulse.Infrastructure";
    private const string ApiAssembly = "FlowPulse.API";

    [Fact]
    public void Domain_ShouldNot_DependOn_Application()
    {
        var result = Types.InAssembly(typeof(Domain.Entities.Workflow).Assembly)
            .ShouldNot().HaveDependencyOn(ApplicationAssembly)
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void Domain_ShouldNot_DependOn_Infrastructure()
    {
        var result = Types.InAssembly(typeof(Domain.Entities.Workflow).Assembly)
            .ShouldNot().HaveDependencyOn(InfrastructureAssembly)
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void Domain_ShouldNot_DependOn_Api()
    {
        var result = Types.InAssembly(typeof(Domain.Entities.Workflow).Assembly)
            .ShouldNot().HaveDependencyOn(ApiAssembly)
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void Application_ShouldNot_DependOn_Infrastructure()
    {
        var result = Types.InAssembly(typeof(Application.DependencyInjection).Assembly)
            .ShouldNot().HaveDependencyOn(InfrastructureAssembly)
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void Application_ShouldNot_DependOn_Api()
    {
        var result = Types.InAssembly(typeof(Application.DependencyInjection).Assembly)
            .ShouldNot().HaveDependencyOn(ApiAssembly)
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void Controllers_ShouldLiveIn_ApiControllersNamespace()
    {
        var result = Types.InAssembly(typeof(API.Controllers.WorkflowsController).Assembly)
            .That().HaveNameEndingWith("Controller")
            .Should().ResideInNamespace("FlowPulse.API.Controllers")
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void DomainEntities_ShouldLiveIn_DomainEntitiesNamespace()
    {
        var result = Types.InAssembly(typeof(Domain.Entities.Workflow).Assembly)
            .That().Inherit(typeof(Domain.Entities.BaseEntity))
            .Should().ResideInNamespace("FlowPulse.Domain.Entities")
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }
}
