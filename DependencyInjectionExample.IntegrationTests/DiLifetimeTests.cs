using FluentAssertions.Common;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using DependencyInjectionExample.Services;

namespace DependencyInjectionExample.IntegrationTests;

public class DiLifetimeTests
{
    private static ServiceProvider BuildProvider()
    {
        // Build a HostApplicationBuilder and reuse the SUT’s exact registrations
        var builder = Host.CreateApplicationBuilder();
        // Minimal config so options bind/validate if accessed
        builder.Configuration["Greeting:Name"] = "Test";
        builder.Configuration["Greeting:IntervalMs"] = "500";

        DependencyInjection.Configure(builder);

        // Build ONLY the service provider for assertions – do not run the host
        // validateScopes: true => resolving scoped services from root will throw (expected)
        return builder.Services.BuildServiceProvider(validateScopes: true);
    }

    [Fact]
    public void IClock_is_singleton_across_root_and_scopes()
    {
        using var root = BuildProvider();

        var fromRoot1 = root.GetRequiredService<IClockService>();
        var fromRoot2 = root.GetRequiredService<IClockService>();
        fromRoot1.Should().BeSameAs(fromRoot2, "singletons are identical from the root provider");

        using var scope1 = root.CreateScope();
        using var scope2 = root.CreateScope();

        var s1Clock = scope1.ServiceProvider.GetRequiredService<IClockService>();
        var s2Clock = scope2.ServiceProvider.GetRequiredService<IClockService>();

        s1Clock.Should().BeSameAs(fromRoot1, "singleton instance is shared across all scopes");
        s2Clock.Should().BeSameAs(fromRoot1, "singleton instance is shared across all scopes");
    }

    [Fact]
    public void IGreetingService_is_scoped_cannot_be_resolved_from_root()
    {
        using var root = BuildProvider();

        Action act = () => root.GetRequiredService<IGreetingService>();
        act.Should().Throw<InvalidOperationException>()
           .WithMessage("*scoped service*");
    }

    [Fact]
    public void IGreetingService_same_within_scope_but_different_across_scopes()
    {
        using var root = BuildProvider();

        using var scope1 = root.CreateScope();
        using var scope2 = root.CreateScope();

        var s1a = scope1.ServiceProvider.GetRequiredService<IGreetingService>();
        var s1b = scope1.ServiceProvider.GetRequiredService<IGreetingService>();
        var s2a = scope2.ServiceProvider.GetRequiredService<IGreetingService>();

        // Same scope => same instance
        s1a.Should().BeSameAs(s1b, "scoped services are singletons within their scope");

        // Different scopes => different instances
        s1a.Should().NotBeSameAs(s2a, "scoped services are unique per scope");
    }
}
