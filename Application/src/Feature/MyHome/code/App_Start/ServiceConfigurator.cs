using BG.Feature.MyHome.Controllers;
using BG.Feature.MyHome.Repositories;
using BG.Feature.MyHome.Services;
using Microsoft.Extensions.DependencyInjection;
using Sitecore.DependencyInjection;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace BG.Feature.MyHome
{
    [ExcludeFromCodeCoverage]
    public class ServiceConfigurator : IServicesConfigurator
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Configure(IServiceCollection serviceCollection)
        {
            serviceCollection.AddScoped(typeof(IMyHomeRepository), typeof(MyHomeRepository));
            serviceCollection.AddScoped(typeof(ISearchHistoryService), typeof(SearchHistoryService));
            serviceCollection.AddScoped(typeof(IDashboardMenuService), typeof(DashboardMenuService));
            serviceCollection.AddTransient(typeof(DashboardMenuController));
            serviceCollection.AddTransient(typeof(SearchHistoryController));
            serviceCollection.AddTransient(typeof(LanguageSwitcherController));
            serviceCollection.AddTransient(typeof(NotificationsController));
            serviceCollection.AddScoped(typeof(INotificationsService), typeof(NotificationsService));
        }
    }
}