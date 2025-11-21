using BG.Feature.Sitemap.Controllers;
using BG.Feature.Sitemap.Repositories;
using BG.Feature.Sitemap.Services;
using Microsoft.Extensions.DependencyInjection;
using Sitecore.DependencyInjection;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace BG.Feature.Sitemap
{
    [ExcludeFromCodeCoverage]
    public class ServiceConfigurator : IServicesConfigurator
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Configure(IServiceCollection serviceCollection)
        {
            serviceCollection.AddScoped<ISitemapSearchService, SitemapSearchService>();
            serviceCollection.AddScoped<ISitemapService, SitemapService>();
            serviceCollection.AddScoped<ISitemapRepository, SitemapRepository>();
            serviceCollection.AddTransient<SitemapController>();
        }
    }
}