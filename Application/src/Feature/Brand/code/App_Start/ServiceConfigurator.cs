using BG.Feature.Brand.Controllers;
using BG.Feature.Brand.Services;
using Microsoft.Extensions.DependencyInjection;
using Sitecore.DependencyInjection;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace BG.Feature.Brand
{
    [ExcludeFromCodeCoverage]
    public class ServiceConfigurator : IServicesConfigurator
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Configure(IServiceCollection serviceCollection)
        {
            serviceCollection.AddScoped(typeof(IAnchorNavigationService), typeof(AnchorNavigationService));
            serviceCollection.AddScoped(typeof(IBrandService), typeof(BrandService));
            serviceCollection.AddTransient(typeof(AnchorNavigationController));
            serviceCollection.AddTransient(typeof(BrandController));
        }
    }
}