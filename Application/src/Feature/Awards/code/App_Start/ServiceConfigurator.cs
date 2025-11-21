using BG.Feature.Awards.Controllers;
using BG.Feature.Awards.Repositories;
using BG.Feature.Awards.Services;
using Microsoft.Extensions.DependencyInjection;
using Sitecore.DependencyInjection;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace BG.Feature.Awards
{
    [ExcludeFromCodeCoverage]
    public class ServiceConfigurator : IServicesConfigurator
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Configure(IServiceCollection serviceCollection)
        {
            serviceCollection.AddScoped<IAwardsRepository, AwardsRepository>();
            serviceCollection.AddScoped<IAwardsService, AwardsService>();
            serviceCollection.AddScoped<IAwardsSearchService, AwardsSearchService>();
            serviceCollection.AddTransient<AwardsController>();
        }
    }
}