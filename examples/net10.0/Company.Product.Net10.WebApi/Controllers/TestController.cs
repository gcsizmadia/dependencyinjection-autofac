// Copyright © 2022-2026 Gabor Csizmadia
// This code is licensed under MIT license (see LICENSE for details)

using System.Linq;
using System.Net.Mime;

using Company.Product.FeatureA;
using Company.Product.Net10.WebApi.Providers;

using EgonsoftHU.Extensions.DependencyInjection;

using Microsoft.AspNetCore.Mvc;

namespace Company.Product.Net10.WebApi.Controllers
{
    [ApiController]
    [Produces(MediaTypeNames.Application.Json)]
    [Route("api/tests")]
    public sealed class TestController : ControllerBase
    {
        private readonly Greeting greeting;
        private readonly ColorProvider colorProvider;

        public TestController(Greeting greeting, ColorProvider colorProvider)
        {
            this.greeting = greeting;
            this.colorProvider = colorProvider;
        }

        [HttpGet]
        public IActionResult Get()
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
