using BG.Feature.Metadata.Controllers;
using BG.Feature.Metadata.Repositories;
using BG.Feature.Metadata.Services;
using Microsoft.Extensions.DependencyInjection;
using Sitecore.DependencyInjection;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace BG.Feature.Metadata
{
    [ExcludeFromCodeCoverage]
    public class ServiceConfigurator : IServicesConfigurator
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Configure(IServiceCollection serviceCollection)
        {
            serviceCollection.AddScoped<IMetadataService, MetadataService>();
            serviceCollection.AddScoped<IPropertiesService, PropertiesService>();
            serviceCollection.AddScoped<IPropertiesSearchService, PropertiesSearchService>();

            serviceCollection.AddScoped<IDevelopmentsRepository, DevelopmentsRepository>();

            serviceCollection.AddTransient<MetadataController>();
        }
    }
}