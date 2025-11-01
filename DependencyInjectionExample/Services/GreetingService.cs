using DependencyInjectionExample.Dto;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DependencyInjectionExample.Services
{
    /// <summary>Scoped service that depends on IClock, ILogger, and IOptions.</summary>
    public interface IGreetingService
    {
        Task SayHelloAsync(CancellationToken ct = default);
    }

    public sealed class GreetingService : IGreetingService
    {
        private readonly IClockService _clock;
        private readonly ILogger<GreetingService> _logger;
        private readonly IOptions<GreetingOptions> _options;

        // Constructor injection (DI provides these).
        public GreetingService(IClockService clock,
                               ILogger<GreetingService> logger,
                               IOptions<GreetingOptions> options)
        {
            _clock = clock;
            _logger = logger;
            _options = options;
        }

        public Task SayHelloAsync(CancellationToken ct = default)
        {
            var opts = _options.Value;
            _logger.LogInformation("Hello {Name}! The time is {UtcNow:O}.",
                opts.Name, _clock.UtcNow);
            return Task.CompletedTask;
        }
    }
}