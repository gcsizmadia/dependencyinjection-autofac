// Copyright © 2022-2026 Gabor Csizmadia
// This code is licensed under MIT license (see LICENSE for details)

using EgonsoftHU.Extensions.DependencyInjection;

using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

using Serilog;

const string OutputTemplate =
    "{Timestamp:yyyy-MM-dd HH:mm:ss.fffffff zzz} [{Level:u3}] [{SourceContext}]::[{SourceMember}] {Message:lj}{NewLine}{Exception}";

Log.Logger =
    new LoggerConfiguration()
        .MinimumLevel.Verbose()
        .WriteTo.Console(outputTemplate: OutputTemplate)
        .WriteTo.Debug(outputTemplate: OutputTemplate)
        .CreateBootstrapLogger();

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// Use default assembly registry with logging.
AssemblyRegistry.UseDefault(new LoggerFactory().AddSerilog(), nameof(Company));

builder.Host.UseServiceProviderFactory(
    AutofacServiceProviderFactoryBuilder.CreateDefault().BuildFactoryDelegate()
);

builder.Host.UseSerilog(
    (hostBuilderContext, services, loggerConfiguration) =>
    {
        loggerConfiguration
            .ReadFrom.Configuration(hostBuilderContext.Configuration)
            .ReadFrom.Services(services)
            .Enrich.FromLogContext();
    }
);

builder.Services.AddControllers().AddControllersAsServices();

WebApplication app = builder.Build();

app.MapControllers();

await app.RunAsync();
