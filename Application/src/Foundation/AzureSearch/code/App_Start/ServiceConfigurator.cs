using BG.Foundation.AzureSearch.Infrastructure.Geolocation.Configuration;
using BG.Foundation.AzureSearch.Infrastructure.GeoLocation.SearchIndex;
using BG.Foundation.AzureSearch.Models.AzureSearch;
using BG.Foundation.AzureSearch.Services.AzureSearch;
using BG.Foundation.AzureSearch.Services.DynamicsSearch.Phase;
using BG.Foundation.AzureSearch.Services.GeoLocation;
using BG.Foundation.AzureSearch.Services.Mhp;
using Microsoft.Extensions.DependencyInjection;
using Sitecore.DependencyInjection;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace BG.Foundation.AzureSearch
{
    [ExcludeFromCodeCoverage]
    public class ServiceConfigurator : IServicesConfigurator
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Configure(IServiceCollection serviceCollection)
        {
            serviceCollection.AddScoped<ISearchSettings, SearchSettingsBase>();
            serviceCollection.AddTransient<SearchIndexResolver>();

            serviceCollection.AddScoped<IGeoLocationSearchService, GeoLocationSearchService>();
            serviceCollection.AddScoped<IIndexConfiguration, IndexConfiguration>();
            serviceCollection.AddScoped<ICustomSearchIndexClient, CustomSearchIndexClient>();
            serviceCollection.AddScoped<IMhpPropertiesSearchService, MhpPropertiesSearchService>();
            serviceCollection.AddScoped<IDynamicsPhasesSearchService, DynamicsPhasesSearchService>();
        }
    }
}