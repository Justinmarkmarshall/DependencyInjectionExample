using DependencyInjectionExample.Dto;
using DependencyInjectionExample.Services;
using DependencyInjectionExample.Workers;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace DependencyInjectionExample
{
    public class DependencyInjection
    {
        public static void Configure(HostApplicationBuilder builder)
        {
            // Options binding + validation
            builder.Services
                .AddOptions<GreetingOptions>()
                .Bind(builder.Configuration.GetSection("Greeting"));

            // Lifetimes
            builder.Services.AddSingleton<IClockService, ClockService>();
            builder.Services.AddScoped<IGreetingService, GreetingService>();

            // Hosted worker (not used by tests, but fine to register)
            builder.Services.AddHostedService<GreeterWorker>();

            // Logging
            builder.Services.AddLogging(logging =>
            {
                logging.ClearProviders();
                logging.AddSimpleConsole(o =>
                {
                    o.SingleLine = true;
                    o.TimestampFormat = "HH:mm:ss ";
                });
            });
        }
    }
}
