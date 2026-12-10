// Copyright © 2022-2026 Gabor Csizmadia
// This code is licensed under MIT license (see LICENSE for details)

#if NET8_0_OR_GREATER
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;

using Autofac;
using Autofac.Builder;
using Autofac.Extensions.DependencyInjection;

using EgonsoftHU.Extensions.Bcl;
using EgonsoftHU.Extensions.DependencyInjection.Internal;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace EgonsoftHU.Extensions.DependencyInjection
{
    /// <summary>
    /// A builder for <see cref="AutofacServiceProviderFactory"/>.
    /// </summary>
    public class AutofacServiceProviderFactoryBuilder
    {
        private bool buildCalled;

        /// <summary>
        /// Initializes a new instance of the <see cref="AutofacServiceProviderFactoryBuilder"/> class with preconfigured defaults.
        /// </summary>
        /// <returns>The <see cref="AutofacServiceProviderFactoryBuilder"/>.</returns>
        public static AutofacServiceProviderFactoryBuilder CreateDefault()
        {
            return new AutofacServiceProviderFactoryBuilder().ConfigureContainer(
                containerBuilder =>
                {
                    containerBuilder.TreatModulesAsServices();
                    containerBuilder.RegisterModule<AutofacAssemblyRegistryModule>();
                }
            );
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutofacServiceProviderFactoryBuilder"/> class with minimal defaults.
        /// </summary>
        /// <returns>The <see cref="AutofacServiceProviderFactoryBuilder"/>.</returns>
        public static AutofacServiceProviderFactoryBuilder CreateCustom()
        {
            return new AutofacServiceProviderFactoryBuilder().ConfigureContainer(
                containerBuilder =>
                {
                    containerBuilder.RegisterModule<AutofacAssemblyRegistryModule>();
                }
            );
        }

        private AutofacServiceProviderFactoryBuilder()
        {
        }

        private ContainerBuildOptions ContainerBuildOptions { get; set; }

        private List<Action<ContainerBuilder>> ConfigureContainerActions { get; } =
#if LANGVERSION12_0_OR_GREATER
            []
#else
            new()
#endif
            ;

        /// <summary>
        /// Sets the container options to use when building the container.
        /// </summary>
        /// <param name="options">The container options to use when building the container.</param>
        /// <returns>The <see cref="AutofacServiceProviderFactoryBuilder"/> instance.</returns>
        public AutofacServiceProviderFactoryBuilder WithContainerBuildOptions(ContainerBuildOptions options)
        {
            ContainerBuildOptions = options;
            return this;
        }

        /// <summary>
        /// Enables configuring the instantiated dependency container. This can be called multiple times and the results will be additive.
        /// </summary>
        /// <param name="configurationAction">
        /// Action on a <see cref="ContainerBuilder"/> that adds component registrations to the container.
        /// </param>
        /// <returns>The <see cref="AutofacServiceProviderFactoryBuilder"/> instance.</returns>
        public AutofacServiceProviderFactoryBuilder ConfigureContainer(Action<ContainerBuilder> configurationAction)
        {
            ConfigureContainerActions.Add(configurationAction);
            return this;
        }

        /// <summary>
        /// Registers an <see cref="IConfiguration"/> instance as module dependency.
        /// </summary>
        /// <param name="configuration">The <see cref="IConfiguration"/> instance.</param>
        /// <returns>The <see cref="AutofacServiceProviderFactoryBuilder"/> instance.</returns>
        public AutofacServiceProviderFactoryBuilder WithConfiguration(IConfiguration configuration)
        {
            configuration.ThrowIfNull();

            return WithModuleDependency(configuration);
        }

        /// <summary>
        /// Registers an <see cref="IHostEnvironment"/> instance as module dependency.
        /// </summary>
        /// <param name="hostEnvironment">The <see cref="IHostEnvironment"/> instance.</param>
        /// <returns>The <see cref="AutofacServiceProviderFactoryBuilder"/> instance.</returns>
        public AutofacServiceProviderFactoryBuilder WithHostEnvironment(IHostEnvironment hostEnvironment)
        {
            hostEnvironment.ThrowIfNull();

            return WithModuleDependency(hostEnvironment);
        }

        /// <summary>
        /// Registers a <typeparamref name="TDependency"/> instance as module dependency.
        /// </summary>
        /// <typeparam name="TDependency">The type of the module dependency.</typeparam>
        /// <param name="dependency">The instance of the <typeparamref name="TDependency"/> type to be registered as module dependency.</param>
        /// <returns>The <see cref="AutofacServiceProviderFactoryBuilder"/> instance.</returns>
        public AutofacServiceProviderFactoryBuilder WithModuleDependency<TDependency>(TDependency dependency)
            where TDependency : class
        {
            ConfigureContainerActions.Add(containerBuilder => containerBuilder.RegisterModuleDependencyInstance(dependency));
            return this;
        }

        /// <summary>
        /// Runs the given actions to initialize the Autofac service provider factory.
        /// This can only be called once.
        /// </summary>
        /// <returns>
        /// An initialized <see cref="AutofacServiceProviderFactory"/> as <see cref="IServiceProviderFactory{TContainerBuilder}"/>.
        /// </returns>
        /// <remarks>
        /// To build the service provider factory, you can call only one of the following methods, and only once:
        /// <list type="bullet">
        /// <item><see cref="Build"/></item>
        /// <item><see cref="BuildFactoryDelegate"/></item>
        /// </list>
        /// <para>
        /// Use the returned instance as a parameter when calling
        /// <see cref="IHostApplicationBuilder.ConfigureContainer{TContainerBuilder}(IServiceProviderFactory{TContainerBuilder}, Action{TContainerBuilder}?)"/>
        /// method.
        /// </para>
        /// </remarks>
        public IServiceProviderFactory<ContainerBuilder> Build()
        {
            if (buildCalled)
            {
                ThrowBuildAlreadyCalled();
            }

            buildCalled = true;

            return BuildDecorator();
        }

        /// <summary>
        /// Runs the given actions to initialize the Autofac service provider factory.
        /// This can only be called once.
        /// </summary>
        /// <returns>
        /// A delegate that registers <see cref="HostBuilderContext.Configuration"/> and <see cref="HostBuilderContext.HostingEnvironment"/>
        /// as module dependencies then returns the initialized <see cref="AutofacServiceProviderFactory"/>
        /// as <see cref="IServiceProviderFactory{TContainerBuilder}"/>.
        /// </returns>
        /// <remarks>
        /// To build the service provider factory, you can call only one of the following methods, and only once:
        /// <list type="bullet">
        /// <item><see cref="Build"/></item>
        /// <item><see cref="BuildFactoryDelegate"/></item>
        /// </list>
        /// <para>
        /// Use the returned delegate as a parameter when calling
        /// <see cref="IHostBuilder.UseServiceProviderFactory{TContainerBuilder}(Func{HostBuilderContext, IServiceProviderFactory{TContainerBuilder}})"/>
        /// method.
        /// </para>
        /// </remarks>
        public Func<HostBuilderContext, IServiceProviderFactory<ContainerBuilder>> BuildFactoryDelegate()
        {
            if (buildCalled)
            {
                ThrowBuildAlreadyCalled();
            }

            buildCalled = true;

            AutofacServiceProviderFactoryBuilder builder = this;

            return hostBuilderContext =>
            {
                return
                    builder
                        .WithModuleDependency(hostBuilderContext.Configuration)
                        .WithModuleDependency(hostBuilderContext.HostingEnvironment)
                        .BuildDecorator();
            };
        }

        private AutofacServiceProviderFactoryDecorator BuildDecorator()
        {
            ReadOnlyCollection<Action<ContainerBuilder>> actions = ConfigureContainerActions.AsReadOnly();

            return new AutofacServiceProviderFactoryDecorator(
                ContainerBuildOptions,
                containerBuilder =>
                {
                    foreach (Action<ContainerBuilder> action in actions)
                    {
                        action.Invoke(containerBuilder);
                    }
                }
            );
        }

        [DoesNotReturn]
        private static bool ThrowBuildAlreadyCalled()
        {
            throw new InvalidOperationException("Build can only be called once.");
        }
    }
}
#endif
