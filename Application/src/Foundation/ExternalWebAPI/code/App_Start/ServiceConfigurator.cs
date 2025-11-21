using BG.Foundation.ExternalWebAPI.Repositories;
using BG.Foundation.ExternalWebAPI.Services;
using BG.Foundation.SessionManager.Services;
using Microsoft.Extensions.DependencyInjection;
using Sitecore.DependencyInjection;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace BG.Foundation.ExternalWebAPI
{
    [ExcludeFromCodeCoverage]
    public class ServiceConfigurator : IServicesConfigurator
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Configure(IServiceCollection serviceCollection)
        {
            serviceCollection.AddScoped<IConnectToDynamicsServices, ConnectToDynamicsServices>();
            serviceCollection.AddScoped<IConnectToDynamicsRepository, ConnectToDynamicsRepository>();
            serviceCollection.AddScoped<IODataRepository, ODataRepository>();
            serviceCollection.AddScoped(typeof(IODataServices<>), typeof(ODataServices<>));
            serviceCollection.AddScoped<IGenericApiRequestHandlerRepository, GenericApiRequestHandlerRepository>();
            serviceCollection.AddScoped<IGenericApiHandlerService, GenericApiHandlerService>();
            serviceCollection.AddScoped<IMhpApiHandlerService, MhpApiHandlerService>();
            serviceCollection.AddScoped<IAdminPlusPropertyService, AdminPlusPropertyService>();
            serviceCollection.AddScoped<IAdminPlusGuideService, AdminPlusGuideService>();
            serviceCollection.AddScoped<ISessionManagerService, SessionManagerService>();
            serviceCollection.AddScoped<IAdminPlusNotificationsService, AdminPlusNotificationsService>();
            serviceCollection.AddScoped<IAdminPlusOptionsAndChoicesService, AdminPlusOptionsAndChoicesService>();
            serviceCollection.AddScoped<IAdminPlusUpgradesService, AdminPlusUpgradesService>();
        }
    }
}