# Egonsoft.HU DependencyInjection Extensions for Autofac

[![GitHub](https://img.shields.io/github/license/gcsizmadia/EgonsoftHU.Extensions.DependencyInjection.Autofac?label=License)](https://opensource.org/licenses/MIT)
[![Nuget](https://img.shields.io/nuget/v/EgonsoftHU.Extensions.DependencyInjection.Autofac?label=NuGet)](https://www.nuget.org/packages/EgonsoftHU.Extensions.DependencyInjection.Autofac)
[![Nuget](https://img.shields.io/nuget/dt/EgonsoftHU.Extensions.DependencyInjection.Autofac?label=Downloads)](https://www.nuget.org/packages/EgonsoftHU.Extensions.DependencyInjection.Autofac)

A dependency module (derived from `Autofac.Module`) that discovers and registers all other dependency modules (derived from `Autofac.Module`).

The dependency modules can have shared dependencies injected into them, e.g. `IConfiguration`, `IHostEnvironment`.

This package also makes it possible to use `IServiceCollection` extension methods inside an Autofac module
since it captures the `IServiceCollection` instance from the host builder and shares it with all the Autofac modules.

## Introduction

The motivations behind this project are:
- to automatically discover and register all dependency modules in projects that are referenced by the startup project
- to be able to access `IConfiguration`, `IHostEnvironment` instances from within the dependency modules
- to be able to use `IServiceCollection` extension methods in them.

## Releases

You can download the package from **nuget.org**: [EgonsoftHU.Extensions.DependencyInjection.Autofac](https://www.nuget.org/packages/EgonsoftHU.Extensions.DependencyInjection.Autofac)

You can find the release notes [here](https://github.com/gcsizmadia/dependencyinjection-autofac/releases).

[Releases](RELEASES.md) under active support or development:

|Version|Release Date|Latest Patch Version|End of Support|Targets|
|-|-|-|-|-|
|11.0|2026-12-10|11.0.0|2028-11-14|`net10.0`, `net11.0`<br/>`net472`<br/>`netstandard2.0`, `netstandard2.1`|
|10.0|2026-12-10|10.0.1|2028-11-14|`net8.0`, `net9.0`, `net10.0`<br/>`net472`<br/>`netstandard2.0`, `netstandard2.1`|

## Summary

This solution uses the following things:
- an assembly registry
- a builder and a decorator for `AutofacServiceProviderFactory`
- an `Autofac` module

## Assembly Registry

The assembly registry contains all the relevant assemblies that may have a dependency module.

It comes from the `EgonsoftHU.Extensions.DependencyInjection.Abstractions` nuget package.

This package will use `AssemblyRegistry.Current` (from `EgonsoftHU.Extensions.DependencyInjection` namespace)
to access the initialized assembly registry.

See its own [README.md](https://github.com/gcsizmadia/dependencyinjection/blob/main/README.md) file on how to initialize the assembly registry.

## Decorator

There is an internal `AutofacServiceProviderFactoryDecorator` type:
- it is an implementation of `IServiceProviderFactory<ContainerBuilder>` interface
- it is a decorator for `Autofac.Extensions.DependencyInjection.AutofacServiceProviderFactory`
- captures the `IServiceCollection` instance passed to the `IServiceProviderFactory<ContainerBuilder>.CreateBuilder(IServiceCollection)` method

The captured `IServiceCollection` instance is passed to the Autofac module below.

## Builder

With the public `AutofacServiceProviderFactoryBuilder` type you can
- configure actions on the `ContainerBuilder`
- register a module dependency instance
- configure how the module dependencies are injected into the modules (ctor or property)
  - see `ContainerBuilder` extension methods below

It has 2 build methods:
- `BuildFactoryDelegate()`
- `Build()`

### `BuildFactoryDelegate()` method

This method can be used with an `IHostBuilder` in the following method:

```csharp
IHostBuilder.UseServiceProviderFactory<ContainerBuilder>(
    Func<HostBuilderContext, IServiceProviderFactory<ContainerBuilder>>
)
```

This delegate will automatically capture `HostBuilderContext.Configuration` and `HostBuilderContext.HostingEnvironment` and
registers them as module dependencies.

**Example:**

```csharp
using EgonsoftHU.Extensions.DependencyInjection;

using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// Use default assembly registry without logging.
AssemblyRegistry.UseDefault(nameof(Company));

builder.Host.UseServiceProviderFactory(
    AutofacServiceProviderFactoryBuilder.CreateDefault().BuildFactoryDelegate()
);
```

### `Build()` method

If you have an `IHostApplicationBuilder` instead of `IHostBuilder` then you can use this method in the following method:

```csharp
IHostApplicationBuilder.ConfigureContainer<ContainerBuilder>(
    IServiceProviderFactory<ContainerBuilder>,
    Action<ContainerBuilder>?
)
```

In this case you need to register the `IConfiguration` and `IHostEnvironment` instances manually.

**Example #1 (Console app):**

```csharp
using EgonsoftHU.Extensions.DependencyInjection;

using Microsoft.Extensions.Hosting;

HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);

// Use default assembly registry without logging.
AssemblyRegistry.UseDefault(nameof(Company));

builder.ConfigureContainer(
    AutofacServiceProviderFactoryBuilder
        .CreateDefault()
        .WithConfiguration(builder.Configuration)
        .WithHostEnvironment(builder.Environment)
        .Build()
);
```

**Example #1 (MAUI app):**

```csharp
using EgonsoftHU.Extensions.DependencyInjection;

using Microsoft.Maui.Hosting;

MauiAppBuilder builder = MauiApp.CreateBuilder();

// Use default assembly registry without logging.
AssemblyRegistry.UseDefault(nameof(Company));

builder.ConfigureContainer(
    AutofacServiceProviderFactoryBuilder
        .CreateDefault()
        .WithConfiguration(builder.Configuration)
        .WithHostEnvironment(builder.Environment)
        .Build()
);
```

**Note:** `MauiAppBuilder.Environment` may not really be useful. It contains an instance of the `MauiHostEnvironment` type that
implements `IHostEnvironment` in such a way that the `EnvironmentName` property cannot be set, and always returns the value `"Production"`.

## Autofac module

This package contains an Autofac module that discovers and registers all other Autofac dependency modules:  
`EgonsoftHU.Extensions.DependencyInjection.AutofacAssemblyRegistryModule`

This `Autofac` module:
1. checks all the assemblies in the assembly registry for types derived from `Autofac.Module` type
1. into a temporary `ContainerBuilder` instance
   - registers them, hence you will be able to inject dependencies into your dependency modules, e.g. `IConfiguration`
   - registers other dependencies you specified, e.g. `IConfiguration`
   - registers a copy of the shared `IServiceCollection` instance  
     (except if you already specified one, but then you need to handle possible service registration overrides)
1. builds the temporary `IContainer` instance
1. resolves the dependency modules from it
1. registers them into the actual `ContainerBuilder` instance
1. finally, the service registrations that are newly added to the shared `IServiceCollection` instance
   are populated into the actual `ContainerBuilder` instance.

**Note:** Step 2 - 4 will happen only if you use one of the following methods:
- `ContainerBuilder.TreatModulesAsServices()` extension method or
- `ContainerBuilder.ConfigureModuleOptions()` extension method that  
  configures `TreatModulesAsServices` and `DependencyInjectionOption` or
- `AutofacServiceProviderFactoryBuilder.CreateDefault()` method.

## `ContainerBuilder` extension methods

The following extension methods are available.

- `ConfigureModuleOptions(Action<ModuleOptions> setupAction)`  
  The following options can be configured:  
  - `TreatModulesAsServices` (i.e. the dependency modules have dependencies, e.g. `IConfiguration`)  
    -> `false` (default) / `true`
  - `DependencyInjectionOption` (how to inject dependencies into the dependency modules)  
    -> `NoInjection` (default), `PropertyInjection`, `ConstructorInjection`
  - `OnModulesRegistered` (a delegate to execute after all the dependency modules are registered)  
    -> `Action<ContainerBuilder>`

- `TreatModulesAsServices()`  
  Configures `ModuleOptions`.
  - `TreatModulesAsServices` will be set to `true`
  - `DependencyInjectionOption` will be set to `ModuleDependencyInjectionOption.PropertyInjection`

- `RegisterModuleDependencyInstance<T>(T instance)`  
  Registers a module dependency into a temporary `ContainerBuilder` from which it will be resolved for the dependency modules.

**Please note:**

- Module dependency instances are registered this way:  
  `ContainerBuilder.RegisterInstance().ExternallyOwned()`
- You might register more instances of type `T` in which case set the type of the property (or the constructor parameter) to `IEnumerable<T>`.

## Examples

### Example for .NET 8+

This is an example Autofac module that uses property injection for its dependencies.

All `required` properties are automatically resolved at the time of object construction,
and are generally treated in much the same way as mandatory constructor arguments.

`public required ... { private get; init; }` provides access and visibility that are similar to constructors:
the property is only settable at construction and not publicly visible to other classes.

**DependencyModule.cs**

```csharp
using Autofac;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

public sealed class DependencyModule : Module
{
    public required IConfiguration Configuration { private get; init; }
    public required IHostEnvironment HostEnvironment { private get; init; }
    public required IServiceCollection Services { private get; init; }

    protected override void Load(ContainerBuilder builder)
    {
        Services
            .AddOptions<MyCustomOptions>()
            .Bind(Configuration.GetSection("MyCustomOptions"))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        builder
            .RegisterType<CustomService>()
            .As<ICustomService>()
            .InstancePerLifetimeScope()
            .WithParameter(new NamedParameter("environmentName", HostEnvironment.EnvironmentName));
    }
}
```

### Example for .NET Framework 4.7.2+

This is an example for an ASP.NET Web API 2 project.

In this case no `AutofacServiceProviderFactory` is used.  
We only use extension methods on `Autofac.ContainerBuilder`.

**WebApiConfig.cs**

```csharp
using System.Web.Http;

namespace Company.Product.NetFx.WebApi
{
    public static partial class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            // Web API configuration and services
            config.ConfigureAutofac();

            // Web API routes
            config.MapHttpAttributeRoutes();

            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/{controller}/{id}",
                defaults: new { id = RouteParameter.Optional }
            );
        }
    }
}
```

**WebApiConfig.Extensions.Autofac.cs**

```csharp
using System.Configuration;
using System.Reflection;
using System.Web.Http;

using Autofac;
using Autofac.Integration.WebApi;

using EgonsoftHU.Extensions.DependencyInjection;

namespace Company.Product.NetFx.WebApi
{
    public partial class WebApiConfig
    {
        public static void ConfigureAutofac(this HttpConfiguration config)
        {
            AssemblyRegistry.UseDefault(nameof(Company));

            var builder = new ContainerBuilder();

            builder
                .TreatModulesAsServices()
                .RegisterModuleDependencyInstance(ConfigurationManager.AppSettings)
                .RegisterModule<AutofacAssemblyRegistryModule>();

            builder.RegisterApiControllers(Assembly.GetExecutingAssembly());
            builder.RegisterWebApiFilterProvider(config);

            IContainer container = builder.Build();

            GlobalConfiguration.Configuration.DependencyResolver =
                new AutofacWebApiDependencyResolver(container);
        }
    }
}
```

**DependencyModule.cs**

```csharp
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
                .RegisterType<SomeService>()
                .AsSelf()
                .SingleInstance()
                .WithParameter(
                    new NamedParameter(
                        "environment",
                        AppSettings?["Environment"] ?? "N/A"
                    )
                )
                .WithParameter(
                    new NamedParameter(
                        "someSetting",
                        AppSettings?["SomeService:SomeSetting"] ?? "N/A"
                    )
                );
        }
    }
}
```

### Additional examples

You can find some example projects in the solutions below:

- [`Company.Product.Net472.slnx` (.NET Framework 4.7.2)](examples/net472/Company.Product.Net472.slnx)
  - `Company.Product.NetFx.WebApi` (ASP.NET Web API 2)
- [`Company.Product.Net10.slnx` (.NET 10)](examples/net10.0/Company.Product.Net10.slnx)
  - `Company.Product.Net10.ConsoleApp` (Console)
  - `Company.Product.Net10.WebApi` (ASP.NET Core Web API)
  - `Company.Product.Net10.MauiClient` (MAUI)
