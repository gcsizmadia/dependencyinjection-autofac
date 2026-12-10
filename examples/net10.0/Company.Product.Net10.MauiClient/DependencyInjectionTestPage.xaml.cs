// Copyright © 2022-2026 Gabor Csizmadia
// This code is licensed under MIT license (see LICENSE for details)

using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

using Company.Product.FeatureA;
using Company.Product.Net10.MauiClient.Providers;

using EgonsoftHU.Extensions.DependencyInjection;

using Microsoft.Extensions.Configuration;
using Microsoft.Maui.Controls;
#if WINDOWS
using Microsoft.UI.Xaml.Controls;
using Microsoft.Web.WebView2.Core;
#endif

namespace Company.Product.Net10.MauiClient
{
    public partial class DependencyInjectionTestPage : ContentPage
    {
        private readonly ColorProvider colorProvider;
        private readonly Greeting greeting;
        private readonly IConfiguration configuration;

        private readonly JsonSerializerOptions options =
            new(JsonSerializerDefaults.Web)
            {
                WriteIndented = true
            };

        public DependencyInjectionTestPage(ColorProvider colorProvider, Greeting greeting, IConfiguration configuration)
        {
            InitializeComponent();

            this.colorProvider = colorProvider;
            this.greeting = greeting;
            this.configuration = configuration;

#if WINDOWS
            AppInfo.HandlerChanged +=
                (sender, e) =>
                {
                    if (sender is not WebView webView)
                    {
                        return;
                    }

                    if (webView.Handler?.PlatformView is not WebView2 webView2)
                    {
                        return;
                    }

                    webView2.CoreWebView2Initialized +=
                        (sender, e) =>
                        {
                            CoreWebView2Settings settings = webView2.CoreWebView2.Settings;

                            settings.AreDefaultScriptDialogsEnabled = false;
                            settings.AreDevToolsEnabled = false;
                            settings.AreHostObjectsAllowed = false;
                            settings.IsScriptEnabled = false;
                            settings.IsWebMessageEnabled = false;
                        };
                };
#endif
        }

        protected override async void OnNavigatedTo(NavigatedToEventArgs args)
        {
            AppInfo.Source = GetWebViewSource("Getting info...");

            await Task.Delay(5000);

            var info = new
            {
                Configuration =
                    configuration
                        .AsEnumerable()
                        .OrderBy(kvp => kvp.Key)
                        .ToDictionary(kvp => kvp.Key, kvp => kvp.Value),
                Greeting = greeting,
                colorProvider.Colors,
                Assemblies =
                    AssemblyRegistry
                        .Current
                        .GetAssemblies()
                        .Select(assembly => assembly.GetName().Name)
                        .ToList()
            };

            string appInfo = JsonSerializer.Serialize(info, options);

            AppInfo.Source = GetWebViewSource(appInfo);
        }

        private static HtmlWebViewSource GetWebViewSource(string content)
        {
            return new HtmlWebViewSource()
            {
                Html = $"<!DOCTYPE html><html><head><title>Dependency Injection Test</title></head><body><pre>{content}</pre></body></html>"
            };
        }
    }
}
