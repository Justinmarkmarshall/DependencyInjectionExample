using DependencyInjectionExample.Services;
using FluentAssertions.Common;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DependencyInjectionExample.IntegrationTests
{
    public class DiRegistrationTests
    {
        private static IServiceCollection BuildServices()
        {
            var builder = Host.CreateApplicationBuilder();

            // minimal config so options binding doesn't complain if something touches it
            builder.Configuration["Greeting:Name"] = "Test";
            builder.Configuration["Greeting:IntervalMs"] = "500";

            DependencyInjection.Configure(builder);
            return builder.Services; // <— Inspect registrations directly
        }

        private static ServiceDescriptor? GetLastDescriptor(IServiceCollection services, Type serviceType)
            => services.LastOrDefault(d => d.ServiceType == serviceType);

        [Fact]
        public void IClock_is_registered_as_singleton_SystemClock()
        {
            var services = BuildServices();

            var desc = GetLastDescriptor(services, typeof(IClockService));
            desc.Should().NotBeNull("IClock should be registered");

            desc!.Lifetime.Should().Be(ServiceLifetime.Singleton, "IClock must be Singleton");
            desc.ImplementationType.Should().Be(typeof(ClockService),
                "IClock should resolve to SystemClock by default");
            desc.ImplementationFactory.Should().BeNull("registered by type, not factory");
            desc.ImplementationInstance.Should().BeNull("registered by type, not instance");
        }

        [Fact]
        public void IGreetingService_is_registered_as_scoped_GreetingService()
        {
            var services = BuildServices();

            var desc = GetLastDescriptor(services, typeof(IGreetingService));
            desc.Should().NotBeNull("IGreetingService should be registered");

            desc!.Lifetime.Should().Be(ServiceLifetime.Scoped, "IGreetingService must be Scoped");
            desc.ImplementationType.Should().Be(typeof(GreetingService),
                "IGreetingService should resolve to GreetingService by default");
            desc.ImplementationFactory.Should().BeNull();
            desc.ImplementationInstance.Should().BeNull();
        }
    }
}
