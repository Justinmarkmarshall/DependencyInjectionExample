using DependencyInjectionExample;
using Microsoft.Extensions.Hosting;

var builder = Host.CreateApplicationBuilder(args);

DependencyInjection.Configure(builder);

var app = builder.Build();
await app.RunAsync();