// Copyright © 2022-2026 Gabor Csizmadia
// This code is licensed under MIT license (see LICENSE for details)

using EgonsoftHU.Extensions.DependencyInjection;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

using Serilog;

namespace Company.Product.Net10.ConsoleApp.Strategies
{
    internal sealed class ApplicationBuilderStrategy : IHostBuilderStrategy
    {
        public IHost GetHost(string[] args)
        {
            HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);

            // Use default assembly registry with logging.
            AssemblyRegistry.UseDefault(new LoggerFactory().AddSerilog(), nameof(Company));

            builder.ConfigureContainer(
                AutofacServiceProviderFactoryBuilder
                    .CreateDefault()
                    .WithConfiguration(builder.Configuration)
                    .WithHostEnvironment(builder.Environment)
                    .Build()
            );

            ConfigureLogging(builder);

            return builder.Build();
        }

        private static void ConfigureLogging(HostApplicationBuilder builder)
        {
            builder.Services.AddSerilog(
                (services, loggerConfiguration) =>
                {
                    loggerConfiguration
                        .ReadFrom.Configuration(services.GetRequiredService<IConfiguration>())
                        .ReadFrom.Services(services)
                        .Enrich.FromLogContext();
                }
            );
        }
    }
}
