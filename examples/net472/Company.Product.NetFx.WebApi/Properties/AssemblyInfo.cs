// Copyright © 2022-2026 Gabor Csizmadia
// This code is licensed under MIT license (see LICENSE for details)

using System.Reflection;
using System.Runtime.InteropServices;

#if DEBUG
[assembly: AssemblyConfiguration(".NETFramework,Version=v4.7.2,Configuration=Debug")]
#else
[assembly: AssemblyConfiguration(".NETFramework,Version=v4.7.2,Configuration=Release")]
#endif
[assembly: ComVisible(false)]
[assembly: Guid("af64252a-a483-491a-97ed-faa49533f4f5")]
[assembly: AssemblyCompany("Egonsoft.HU")]
[assembly: AssemblyCopyright("Copyright © 2022-2026 Gabor Csizmadia")]
[assembly: AssemblyProduct("Example for using Egonsoft.HU DependencyInjection Extensions for Autofac")]
[assembly: AssemblyTitle("Company.Product.NetFx.NetFx.WebApi")]
[assembly: AssemblyDescription("Web API (net472)")]
[assembly: AssemblyVersion("1.0.0.0")]
[assembly: AssemblyFileVersion("1.0.0.0")]
