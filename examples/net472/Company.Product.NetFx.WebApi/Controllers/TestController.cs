// Copyright © 2022-2026 Gabor Csizmadia
// This code is licensed under MIT license (see LICENSE for details)

using System.Linq;
using System.Web.Http;

using Company.Product.FeatureA;
using Company.Product.NetFx.WebApi.Providers;

using EgonsoftHU.Extensions.DependencyInjection;

namespace Company.Product.NetFx.WebApi.Controllers
{
    public class TestController : ApiController
    {
        private readonly Greeting greeting;
        private readonly ColorProvider colorProvider;

        public TestController(Greeting greeting, ColorProvider colorProvider)
        {
            this.greeting = greeting;
            this.colorProvider = colorProvider;
        }

        [HttpGet]
        [Route("api/tests")]
        public IHttpActionResult Get()
        {
            return Ok(
                new
                {
                    Greeting = greeting,
                    colorProvider.Colors,
                    Assemblies =
                        AssemblyRegistry
                            .Current
                            .GetAssemblies()
                            .Select(assembly => assembly.GetName().Name)
                            .ToArray()
                }
            );
        }
    }
}
