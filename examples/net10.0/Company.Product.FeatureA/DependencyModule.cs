// Copyright © 2022-2026 Gabor Csizmadia
// This code is licensed under MIT license (see LICENSE for details)

using Autofac;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace Company.Product.FeatureA
{
    public sealed class DependencyModule : Module
    {
        public required IConfiguration Configuration { private get; init; }

        public required IHostEnvironment HostEnvironment { private get; init; }

        protected override void Load(ContainerBuilder builder)
        {
            builder
                .RegisterType<Greeting>()
                .AsSelf()
                .SingleInstance()
                .WithParameter(new NamedParameter("environment", HostEnvironment.EnvironmentName))
                .WithParameter(new NamedParameter("message", Configuration.GetSection("GreetingService")["Message"] ?? "N/A"));
        }
    }
}
