using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DependencyInjectionExample.Dto
{
    /// <summary>Options bound from appsettings.json (via DI).</summary>
    public class GreetingOptions
    {
        [Required]
        public string Name { get; set; } = "";

        [Range(1, int.MaxValue)]
        public int IntervalMs { get; set; } = 1000;
    }
}
