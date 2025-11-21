using BG.Foundation.CookiesManager.Repositories;
using BG.Foundation.CookiesManager.Services;
using Microsoft.Extensions.DependencyInjection;
using Sitecore.DependencyInjection;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Web;


namespace BG.Foundation.CookiesManager
{
    [ExcludeFromCodeCoverage]
    public class ServiceConfigurator : IServicesConfigurator
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Configure(IServiceCollection serviceCollection)
        {
            serviceCollection.AddScoped<ICookiesRepository>(s => System.Web.HttpContext.Current != null ? new CookiesRepository(new HttpRequestWrapper(System.Web.HttpContext.Current.Request), new HttpResponseWrapper(System.Web.HttpContext.Current.Response)) : new CookiesRepository(null, null));

            serviceCollection.AddScoped<ICookiesService, CookiesService>();
        }
    }
}
