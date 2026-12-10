// Copyright © 2022-2026 Gabor Csizmadia
// This code is licensed under MIT license (see LICENSE for details)

using System.Collections.Generic;

using EgonsoftHU.Extensions.DependencyInjection;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Maui.Controls.Hosting;
using Microsoft.Maui.Hosting;

using Serilog;

namespace Company.Product.Net10.MauiClient
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            const string OutputTemplate =
                "{Timestamp:yyyy-MM-dd HH:mm:ss.fffffff zzz} [{Level:u3}] [{SourceContext}]::[{SourceMember}] {Message:lj}{NewLine}{Exception}";

            Log.Logger =
                new LoggerConfiguration()
                    .MinimumLevel.Verbose()
                    .WriteTo.Debug(outputTemplate: OutputTemplate)
                    .CreateLogger();

            MauiAppBuilder builder = MauiApp.CreateBuilder();

            // Use default assembly registry with logging.
            AssemblyRegistry.UseDefault(new LoggerFactory().AddSerilog(), nameof(Company));

            builder.ConfigureContainer(
                AutofacServiceProviderFactoryBuilder
                    .CreateDefault()
                    .WithConfiguration(builder.Configuration)
                    .WithHostEnvironment(builder.Environment)
                    .Build()
            );

            builder.Logging.AddSerilog(dispose: true);

            builder.Configuration.AddInMemoryCollection(
                new Dictionary<string, string?>()
                {
                    ["GreetingService:Message"] = "Welcome to the app from MauiProgram.cs file."
                }
            );

            builder
                .UseMauiApp<App>()
                .ConfigureFonts(
                    fonts =>
                    {
                        fonts
                            .AddFont("OpenSans-Regular.ttf", "OpenSansRegular")
                            .AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                    }
                );

            return builder.Build();
        }
    }
}
