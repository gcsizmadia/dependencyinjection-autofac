// Copyright © 2022-2026 Gabor Csizmadia
// This code is licensed under MIT license (see LICENSE for details)

using System;

using Company.Product.FeatureA;
using Company.Product.Net10.ConsoleApp.Providers;
using Company.Product.Net10.ConsoleApp.Strategies;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

using Serilog;

InitializeLogging();

IHostBuilderStrategy strategy =
    Random.Shared.NextDouble() > 0.5d
        ? new DefaultBuilderStrategy()
        : new ApplicationBuilderStrategy();

using IHost host = strategy.GetHost(args);

await host.StartAsync();

DoWork();

host.Services.GetRequiredService<IHostApplicationLifetime>().StopApplication();
await host.WaitForShutdownAsync();

static void InitializeLogging()
{
    const string OutputTemplate =
        "{Timestamp:yyyy-MM-dd HH:mm:ss.fffffff zzz} [{Level:u3}] [{SourceContext}]::[{SourceMember}] {Message:lj}{NewLine}{Exception}";

    Log.Logger =
        new LoggerConfiguration()
            .MinimumLevel.Verbose()
            .WriteTo.Console(outputTemplate: OutputTemplate)
            .WriteTo.Debug(outputTemplate: OutputTemplate)
            .CreateBootstrapLogger();
}

void DoWork()
{
    using IServiceScope scope = host.Services.CreateScope();

    Greeting greeting = scope.ServiceProvider.GetRequiredService<Greeting>();
    ColorProvider colorProvider = scope.ServiceProvider.GetRequiredService<ColorProvider>();

    string[] contents = [greeting.ToString(), .. colorProvider.Colors];

    foreach (string content in contents)
    {
        Console.WriteLine(content);
    }
}
