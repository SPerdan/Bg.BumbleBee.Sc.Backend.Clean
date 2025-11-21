using BG.Foundation.EntityFramework.Repositories;
using BG.Foundation.EntityFramework.Services;
using Microsoft.Extensions.DependencyInjection;
using Sitecore.DependencyInjection;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace BG.Foundation.EntityFramework
{
    [ExcludeFromCodeCoverage]
    public class ServiceConfigurator : IServicesConfigurator
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Configure(IServiceCollection serviceCollection)
        {
            serviceCollection.AddTransient<UserProfileContext>();
            serviceCollection.AddScoped(typeof(IBaseRepository<>), typeof(BaseRepository<>));
            serviceCollection.AddScoped<ISavedFavoritesService, SavedFavoritesService>();
            serviceCollection.AddScoped<ISavedFavoritesRepository, SavedFavoritesRepository>();
            serviceCollection.AddTransient<ISavedSearchesRepository, SavedSearchesRepository>();
            serviceCollection.AddTransient<ISavedSearchesService, SavedSearchesService>();
        }
    }
}