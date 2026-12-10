// Copyright © 2022-2026 Gabor Csizmadia
// This code is licensed under MIT license (see LICENSE for details)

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
            AssemblyRegistry.UseDefault(loggerFactory, nameof(Company));

            var builder = new ContainerBuilder();

            builder
                .TreatModulesAsServices()
                .RegisterModuleDependencyInstance(ConfigurationManager.AppSettings)
                .RegisterModule<AutofacAssemblyRegistryModule>();

            builder.RegisterApiControllers(Assembly.GetExecutingAssembly());
            builder.RegisterWebApiFilterProvider(config);

            IContainer container = builder.Build();

            GlobalConfiguration.Configuration.DependencyResolver = new AutofacWebApiDependencyResolver(container);
        }
    }
}
