using BG.Foundation.SessionManager.Repositories;
using BG.Foundation.SessionManager.Services;
using Microsoft.Extensions.DependencyInjection;
using Sitecore.DependencyInjection;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace BG.Foundation.SessionManager
{
    [ExcludeFromCodeCoverage]
    public class ServiceConfigurator : IServicesConfigurator
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Configure(IServiceCollection serviceCollection)
        {
            serviceCollection.AddScoped(typeof(ISessionManagerRepository), typeof(SessionManagerRepository));
            serviceCollection.AddScoped(typeof(ISessionManagerService), typeof(SessionManagerService));
        }
    }
}