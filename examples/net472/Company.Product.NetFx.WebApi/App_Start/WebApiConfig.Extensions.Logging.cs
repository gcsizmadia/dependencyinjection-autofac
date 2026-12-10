// Copyright © 2022-2026 Gabor Csizmadia
// This code is licensed under MIT license (see LICENSE for details)

using System.Web.Http;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

using Serilog;

namespace Company.Product.NetFx.WebApi
{
    public static partial class WebApiConfig
    {
        private static ILoggerFactory loggerFactory = NullLoggerFactory.Instance;

        public static void ConfigureLogging(this HttpConfiguration _)
        {
            const string OutputTemplate =
                "{Timestamp:yyyy-MM-dd HH:mm:ss.fffffff zzz} [{Level:u3}] [{SourceContext}]::[{SourceMember}] {Message:lj}{NewLine}{Exception}";

            Log.Logger =
                new LoggerConfiguration()
                    .MinimumLevel.Verbose()
                    .WriteTo.Console(outputTemplate: OutputTemplate)
                    .WriteTo.Debug(outputTemplate: OutputTemplate)
                    .CreateLogger();

            loggerFactory = new LoggerFactory().AddSerilog(Log.Logger);
        }
    }
}
