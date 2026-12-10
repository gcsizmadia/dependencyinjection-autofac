// Copyright © 2022-2026 Gabor Csizmadia
// This code is licensed under MIT license (see LICENSE for details)

using System.Linq;

using Autofac;

using Company.Product.Net10.MauiClient.Providers;

using Microsoft.Maui.Controls;

namespace Company.Product.Net10.MauiClient.DependencyInjection
{
    public sealed class DependencyModule : Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            builder.RegisterType<ColorProvider>().AsSelf().SingleInstance();

            ThisAssembly
                .GetExportedTypes()
                .Where(type => typeof(ContentPage).IsAssignableFrom(type) && !type.IsAbstract)
                .ToList()
                .ForEach(type => builder.RegisterType(type).AsSelf().SingleInstance());
        }
    }
}
