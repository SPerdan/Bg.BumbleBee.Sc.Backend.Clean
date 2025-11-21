using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.BumbleBeeScSettings.Repositories;
using BG.Foundation.BumbleBeeScSettings.Services;
using BG.Foundation.BumbleBeeScSettings.Utils;
using Microsoft.Extensions.DependencyInjection;
using Sitecore.Abstractions;
using Sitecore.DependencyInjection;
using Sitecore.Resources.Media;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace BG.Foundation.BumbleBeeScSettings
{
    [ExcludeFromCodeCoverage]
    public class ServiceConfigurator : IServicesConfigurator
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Configure(IServiceCollection serviceCollection)
        {
            // replacing default BaseMediaProvider
            serviceCollection.AddSingleton<BaseMediaManager>(s =>
                new CustomMediaServiceProvider(
                    new DefaultMediaManager(
                        s.GetService<BaseFactory>(),
                        s.GetService<MediaProvider>()
                    )));

            serviceCollection.AddTransient<IMediaItemExtensions, MediaItemExtensions>();
            serviceCollection.AddTransient<IBaseSitecoreRepository, BaseSitecoreRepository>();
            serviceCollection.AddTransient<IBaseSearchHistoryService, BaseSearchHistoryService>();
            serviceCollection.AddTransient<ICustomLookupSources, CustomLookupSources>();
            serviceCollection.AddSingleton<BasePreviewManager, CustomPreviewManager.CustomPreviewManager>();
        }
    }
}