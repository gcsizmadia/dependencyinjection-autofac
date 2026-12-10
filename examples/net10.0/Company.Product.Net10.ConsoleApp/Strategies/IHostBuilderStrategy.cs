// Copyright © 2022-2026 Gabor Csizmadia
// This code is licensed under MIT license (see LICENSE for details)

using Microsoft.Extensions.Hosting;

namespace Company.Product.Net10.ConsoleApp.Strategies
{
    internal interface IHostBuilderStrategy
    {
        IHost GetHost(string[] args);
    }
}
