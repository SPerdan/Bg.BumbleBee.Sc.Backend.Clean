using BG.Feature.Inspiration.Controllers;
using BG.Feature.Inspiration.Repositories;
using BG.Feature.Inspiration.Services;
using Microsoft.Extensions.DependencyInjection;
using Sitecore.DependencyInjection;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace BG.Feature.Inspiration
{
    [ExcludeFromCodeCoverage]
    public class ServiceConfigurator : IServicesConfigurator
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Configure(IServiceCollection serviceCollection)
        {
            serviceCollection.AddScoped<IInspirationRepository, InspirationRepository>();
            serviceCollection.AddScoped<IInspirationService, InspirationService>();
            serviceCollection.AddTransient<InspirationController>();
        }
    }
}