using BG.Foundation.Common.Controllers;
using BG.Foundation.Common.Repositories;
using BG.Foundation.Common.Services;
using Microsoft.Extensions.DependencyInjection;
using Sitecore.DependencyInjection;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace BG.Foundation.Common
{
    [ExcludeFromCodeCoverage]
    public class ServiceConfigurator : IServicesConfigurator
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Configure(IServiceCollection serviceCollection)
        {
            serviceCollection.AddScoped(typeof(ILanguageRepository), typeof(LanguageRepository));
            serviceCollection.AddScoped(typeof(ILanguageSwitcherService), typeof(LanguageSwitcherService));
            serviceCollection.AddScoped(typeof(IUserProfileService), typeof(UserProfileService));          
            serviceCollection.AddScoped(typeof(IUserProfileRepository), typeof(UserProfileRepository));
            serviceCollection.AddScoped(typeof(IMhpDevelopmentService), typeof(MhpDevelopmentService));
            serviceCollection.AddScoped(typeof(IPropertiesCommonService), typeof(PropertiesCommonService));
            serviceCollection.AddScoped(typeof(IPropertiesCommonRepository), typeof(PropertiesCommonRepository));
            serviceCollection.AddScoped(typeof(IBrightEdgeService), typeof(BrightEdgeService));
            serviceCollection.AddTransient(typeof(BrightEdgeController));
            serviceCollection.AddTransient<ITrackingDetailsCookieService, TrackingDetailsCookieService>();
            serviceCollection.AddTransient(typeof(TrackingDetailsCookieController));
        }
    }
}