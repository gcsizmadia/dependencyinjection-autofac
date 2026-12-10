// Copyright © 2022-2026 Gabor Csizmadia
// This code is licensed under MIT license (see LICENSE for details)

using EgonsoftHU.Extensions.DependencyInjection;

using Microsoft.Extensions.Hosting;

using Serilog;

namespace Company.Product.Net10.ConsoleApp.Strategies
{
    internal sealed class DefaultBuilderStrategy : IHostBuilderStrategy
    {
        public IHost GetHost(string[] args)
        {
            IHostBuilder builder = Host.CreateDefaultBuilder(args);

            // Use default assembly registry with no logging.
            AssemblyRegistry.UseDefault(nameof(Company));

            builder.UseServiceProviderFactory(
                AutofacServiceProviderFactoryBuilder.CreateDefault().BuildFactoryDelegate()
            );

            ConfigureLogging(builder);

            return builder.Build();
        }

        private static void ConfigureLogging(IHostBuilder builder)
        {
            builder.UseSerilog(
                (hostBuilderContext, services, loggerConfiguration) =>
                {
                    loggerConfiguration
                        .ReadFrom.Configuration(hostBuilderContext.Configuration)
                        .ReadFrom.Services(services)
                        .Enrich.FromLogContext();
                }
            );
        }
    }
}
