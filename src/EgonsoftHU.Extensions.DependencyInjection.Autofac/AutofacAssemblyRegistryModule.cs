// Copyright © 2022-2026 Gabor Csizmadia
// This code is licensed under MIT license (see LICENSE for details)

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

using Autofac;
using Autofac.Core;
using Autofac.Extensions.DependencyInjection;

using EgonsoftHU.Extensions.Bcl;
using EgonsoftHU.Extensions.DependencyInjection.Internal;

using Microsoft.Extensions.DependencyInjection;

using Module = Autofac.Module;

namespace EgonsoftHU.Extensions.DependencyInjection
{
    /// <summary>
    /// Registers all other dependency modules that are derived from <see cref="Module"/> type.
    /// </summary>
    public sealed class AutofacAssemblyRegistryModule : Module
    {
        private static IServiceCollection ExternallyRegisteredServices { get; set; } = new ServiceCollection();

        private static List<Action<ContainerBuilder>> RegisterModuleDependencyInstanceActions { get; } =
#if LANGVERSION12_0_OR_GREATER
            []
#else
            new()
#endif
            ;

        internal static void AddServices(IEnumerable<ServiceDescriptor> services)
        {
            ExternallyRegisteredServices.AddRange(services);
        }

        internal static void RegisterModuleDependencyInstanceAction(Action<ContainerBuilder> configurationAction)
        {
            RegisterModuleDependencyInstanceActions.Add(configurationAction);
        }

        /// <inheritdoc/>
        protected override void Load(ContainerBuilder builder)
        {
            Assembly[] assemblies =
                AssemblyRegistry
                    .Current
                    .GetAssemblies()
                    .Where(assembly => assembly != ThisAssembly)
                    .ToArray();

            RegisterAssemblyModules(builder, assemblies);
        }

        private static void RegisterAssemblyModules(ContainerBuilder builder, Assembly[] assemblies)
        {
            ModuleOptions moduleOptions = ModuleOptions.Current;

            if (!moduleOptions.TreatModulesAsServices)
            {
                builder.RegisterAssemblyModules(assemblies);
                return;
            }

            var modulesContainerBuilder = new ContainerBuilder();

            RegisterModuleDependencies(modulesContainerBuilder);

            RegisterModules(modulesContainerBuilder, moduleOptions, assemblies);

            using IContainer modulesContainer = modulesContainerBuilder.Build();

            IEnumerable<IModule> modules = modulesContainer.Resolve<IEnumerable<IModule>>();
            IServiceCollection services = modulesContainer.Resolve<IServiceCollection>();

            builder.RegisterCallback(
                componentRegistryBuilder =>
                {
                    foreach (IModule module in modules)
                    {
                        module.Configure(componentRegistryBuilder);
                    }

                    if (services is SharedServiceCollection)
                    {
                        var servicesAddedByModules = new ServiceCollection();
                        servicesAddedByModules.AddRange(services.Except(ExternallyRegisteredServices));

                        services = servicesAddedByModules;
                    }

                    new ServiceCollectionDependencyModule(services, moduleOptions.OnModulesRegistered).Configure(componentRegistryBuilder);
                }
            );
        }

        private static void RegisterModuleDependencies(ContainerBuilder builder)
        {
            foreach (Action<ContainerBuilder> action in RegisterModuleDependencyInstanceActions)
            {
                action.Invoke(builder);
            }

            var serviceCollection = new SharedServiceCollection();
            serviceCollection.AddRange(ExternallyRegisteredServices);

            builder
                .RegisterInstance<IServiceCollection>(serviceCollection)
                .IfNotRegistered(typeof(IServiceCollection));
        }

        private static void RegisterModules(ContainerBuilder builder, ModuleOptions moduleOptions, Assembly[] assemblies)
        {
            Type[] moduleTypes = GetModuleTypes(assemblies);

            foreach (Type moduleType in moduleTypes)
            {
                switch (moduleOptions.DependencyInjectionOption)
                {
                    case ModuleDependencyInjectionOption.PropertyInjection:
                        builder
                            .RegisterType(moduleType)
                            .As<IModule>()
                            .SingleInstance()
                            .PropertiesAutowired();
                        break;

                    case ModuleDependencyInjectionOption.ConstructorInjection:
                        builder
                            .RegisterType(moduleType)
                            .As<IModule>()
                            .SingleInstance();
                        break;

                    case ModuleDependencyInjectionOption.NoInjection:
                    default:
                        break;
                }
            }
        }

        private static Type[] GetModuleTypes(IEnumerable<Assembly> assemblies)
        {
            return
                assemblies
                    .SelectMany(
                        assembly =>
                        assembly
                            .DefinedTypes
                            .Where(typeInfo => !typeInfo.IsAbstract && typeof(IModule).IsAssignableFrom(typeInfo.AsType()))
                            .Select(typeInfo => typeInfo.AsType())
                    )
                    .ToArray();
        }

        private sealed class ServiceCollectionDependencyModule : Module
        {
            private readonly IServiceCollection services;
            private readonly Action<ContainerBuilder>? action;

            public ServiceCollectionDependencyModule(IServiceCollection services, Action<ContainerBuilder>? action)
            {
                this.services = services;
                this.action = action;
            }

            protected override void Load(ContainerBuilder builder)
            {
                action?.Invoke(builder);

                builder.Populate(services);
            }
        }
    }
}
