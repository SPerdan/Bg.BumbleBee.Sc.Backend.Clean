using BG.Project.BGWebsite.PortalFeed.Builders;
using BG.Project.BGWebsite.PortalFeed.Services;
using Microsoft.Extensions.DependencyInjection;
using Sitecore.DependencyInjection;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace BG.Project.BGWebsite
{
    [ExcludeFromCodeCoverage]
    public class ServiceConfigurator : IServicesConfigurator
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Configure(IServiceCollection serviceCollection)
        {
            serviceCollection.AddTransient<IPortalFeedMediaService, PortalFeedMediaService>();
            serviceCollection.AddTransient<IPortalFeedBuilder, PortalFeedBuilder>();
        }
    }
}