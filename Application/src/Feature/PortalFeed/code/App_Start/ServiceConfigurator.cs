using BG.Feature.PortalFeed.Repositories;
using BG.Feature.PortalFeed.Services;
using Microsoft.Extensions.DependencyInjection;
using Sitecore.DependencyInjection;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace BG.Feature.PortalFeed
{
    [ExcludeFromCodeCoverage]
    public class ServiceConfigurator : IServicesConfigurator
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Configure(IServiceCollection serviceCollection)
        {
            serviceCollection.AddScoped<IPortalFeedRepository, PortalFeedRepository>();

            serviceCollection.AddScoped<IPortalFeedService, PortalFeedService>();
        }
    }
}