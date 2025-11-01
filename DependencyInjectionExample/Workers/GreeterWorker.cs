using DependencyInjectionExample.Dto;
using DependencyInjectionExample.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DependencyInjectionExample.Workers
{

    /// <summary>
    /// BackgroundService demonstrates creating a DI scope each iteration:
    /// every loop we resolve a fresh scoped IGreetingService.
    /// </summary>
    public sealed class GreeterWorker : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IOptionsMonitor<GreetingOptions> _options;
        private readonly ILogger<GreeterWorker> _logger;

        public GreeterWorker(IServiceScopeFactory scopeFactory,
                             IOptionsMonitor<GreetingOptions> options,
                             ILogger<GreeterWorker> logger)
        {
            _scopeFactory = scopeFactory;
            _options = options;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Greeter worker starting…");

            while (!stoppingToken.IsCancellationRequested)
            {
                using var scope = _scopeFactory.CreateScope();
                var greeter = scope.ServiceProvider.GetRequiredService<IGreetingService>();
                await greeter.SayHelloAsync(stoppingToken);

                var delay = _options.CurrentValue.IntervalMs;
                await Task.Delay(delay, stoppingToken);
            }
        }
    }
}
