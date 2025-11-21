using BG.Feature.NewsAndInsights.Controllers;
using BG.Feature.NewsAndInsights.Repositories;
using BG.Feature.NewsAndInsights.Services;
using Microsoft.Extensions.DependencyInjection;
using Sitecore.DependencyInjection;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace BG.Feature.NewsAndInsights
{
    [ExcludeFromCodeCoverage]
    public class ServiceConfigurator : IServicesConfigurator
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Configure(IServiceCollection serviceCollection)
        {
            serviceCollection.AddScoped<INewsRepository, NewsRepository>();
            serviceCollection.AddScoped<IInspirationRepository, InspirationRepository>();
            serviceCollection.AddScoped<IBlogRepository, BlogRepository>();
            serviceCollection.AddScoped<INewsSearchService, NewsSearchService>();
            serviceCollection.AddScoped<IDevelopmentNewsSearchService, DevelopmentNewsSearchService>();
            serviceCollection.AddScoped<INewsService, NewsService>();
            serviceCollection.AddTransient<NewsController>();
            serviceCollection.AddScoped<DevelopmentNewsController>();

            serviceCollection.AddScoped<IRssNewsFeedService, RssNewsFeedService>();
            serviceCollection.AddTransient<RssNewsFeedController>();
        }
    }
}