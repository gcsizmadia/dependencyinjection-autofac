// Copyright © 2022-2026 Gabor Csizmadia
// This code is licensed under MIT license (see LICENSE for details)

using Autofac;

using Company.Product.NetFx.WebApi.Providers;

namespace Company.Product.NetFx.WebApi.DependencyInjection
{
    public sealed class DependencyModule : Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            builder.RegisterType<ColorProvider>().AsSelf().SingleInstance();
        }
    }
}
