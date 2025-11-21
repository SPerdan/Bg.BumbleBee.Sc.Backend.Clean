using BG.Feature.GlobalSearch.Controllers;
using BG.Feature.GlobalSearch.Services;
using Microsoft.Extensions.DependencyInjection;
using Sitecore.DependencyInjection;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace BG.Feature.GlobalSearch
{
    [ExcludeFromCodeCoverage]
    public class ServiceConfigurator : IServicesConfigurator
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Configure(IServiceCollection serviceCollection)
        {
            serviceCollection.AddScoped<IGlobalSearchService, GlobalSearchService>();
            serviceCollection.AddTransient<GlobalSearchController>();
        }
    }
}