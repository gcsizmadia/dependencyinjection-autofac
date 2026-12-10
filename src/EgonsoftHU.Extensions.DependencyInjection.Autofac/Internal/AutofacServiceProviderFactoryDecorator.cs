// Copyright © 2022-2026 Gabor Csizmadia
// This code is licensed under MIT license (see LICENSE for details)

#if NET8_0_OR_GREATER
using System;

using Autofac;
using Autofac.Builder;
using Autofac.Extensions.DependencyInjection;

using EgonsoftHU.Extensions.Bcl;

using Microsoft.Extensions.DependencyInjection;

namespace EgonsoftHU.Extensions.DependencyInjection.Internal
{
    internal sealed class AutofacServiceProviderFactoryDecorator : IServiceProviderFactory<ContainerBuilder>
    {
        private readonly AutofacServiceProviderFactory autofacServiceProviderFactory;

        internal AutofacServiceProviderFactoryDecorator(
            ContainerBuildOptions containerBuildOptions,
            Action<ContainerBuilder>? configurationAction = null
        )
        {
            autofacServiceProviderFactory = new(containerBuildOptions, configurationAction);
        }

        /// <inheritdoc/>
        public ContainerBuilder CreateBuilder(IServiceCollection services)
        {
            services.ThrowIfNull();

            AutofacAssemblyRegistryModule.AddServices(services);

            return autofacServiceProviderFactory.CreateBuilder(services);
        }

        /// <inheritdoc/>
        public IServiceProvider CreateServiceProvider(ContainerBuilder containerBuilder)
        {
            containerBuilder.ThrowIfNull();

            return autofacServiceProviderFactory.CreateServiceProvider(containerBuilder);
        }
    }
}
#endif
