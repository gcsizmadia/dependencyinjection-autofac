// Copyright © 2022-2026 Gabor Csizmadia
// This code is licensed under MIT license (see LICENSE for details)

using Autofac;

using Company.Product.Net10.ConsoleApp.Providers;

namespace Company.Product.Net10.ConsoleApp.DependencyInjection
{
    public sealed class DependencyModule : Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            builder.RegisterType<ColorProvider>().AsSelf().SingleInstance();
        }
    }
}
