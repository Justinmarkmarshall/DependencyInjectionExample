using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DependencyInjectionExample.Services
{
    /// <summary>Small abstraction for time (easy to fake in tests).</summary>
    public interface IClockService
    {
        DateTime UtcNow { get; }
    }

    public sealed class ClockService : IClockService
    {
        public DateTime UtcNow => DateTime.UtcNow;
    }
}
