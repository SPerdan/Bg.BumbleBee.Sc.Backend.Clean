using BG.Foundation.Maps.Utils;
using Microsoft.Extensions.DependencyInjection;
using Sitecore.DependencyInjection;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace BG.Foundation.Maps
{
    [ExcludeFromCodeCoverage]
    public class ServiceConfigurator : IServicesConfigurator
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Configure(IServiceCollection serviceCollection)
        {
            serviceCollection.AddScoped<IBingGeodataManager, BingGeodataManager>();
            serviceCollection.AddScoped<IBoundaryAlgorithm, BoundaryAlgorithm3>();
        }
    }
}