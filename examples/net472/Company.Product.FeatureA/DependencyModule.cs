// Copyright © 2022-2026 Gabor Csizmadia
// This code is licensed under MIT license (see LICENSE for details)

using System.Collections.Specialized;

using Autofac;

namespace Company.Product.FeatureA
{
    public sealed class DependencyModule : Module
    {
        public NameValueCollection AppSettings { get; set; }

        protected override void Load(ContainerBuilder builder)
        {
            builder
                .RegisterType<Greeting>()
                .AsSelf()
                .SingleInstance()
                .WithParameter(new NamedParameter("environment", AppSettings?["Environment"] ?? "N/A"))
                .WithParameter(new NamedParameter("message", AppSettings?["GreetingService:Message"] ?? "N/A"));
        }
    }
}
