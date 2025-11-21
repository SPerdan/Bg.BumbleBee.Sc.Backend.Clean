using BG.Feature.Navigation.Controllers;
using BG.Feature.Navigation.Repositories;
using BG.Feature.Navigation.Services;
using Microsoft.Extensions.DependencyInjection;
using Sitecore.DependencyInjection;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace BG.Feature.Navigation
{
    [ExcludeFromCodeCoverage]
    public class ServiceConfigurator : IServicesConfigurator
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Configure(IServiceCollection serviceCollection)
        {
            serviceCollection.AddScoped<INavigationRepository, NavigationRepository>();
            serviceCollection.AddScoped<INavigationService, NavigationService>();
            serviceCollection.AddScoped<IDevelopmentSubMenuService, DevelopmentSubMenuService>();
            serviceCollection.AddScoped<IPhaseSubmenuService, PhaseSubmenuService>();
            serviceCollection.AddScoped<IPropertySubMenuService, PropertySubMenuService>();
            serviceCollection.AddScoped<ICommercialUnitsSubmenuService, CommercialUnitsSubmenuService>();
            serviceCollection.AddScoped<IMyHomePlusPropertySearchService, MyHomePlusPropertySearchService>();
            serviceCollection.AddTransient<TopNavigationController>();
            serviceCollection.AddTransient<FooterController>();
            serviceCollection.AddTransient<DevelopmentSubmenuController>();
            serviceCollection.AddTransient<PhaseSubmenuController>();
            serviceCollection.AddTransient<PropertySubmenuController>();
            serviceCollection.AddTransient<CommercialUnitsSubmenuController>();
        }
    }
}