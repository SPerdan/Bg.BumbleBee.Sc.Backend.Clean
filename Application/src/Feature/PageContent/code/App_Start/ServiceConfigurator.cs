using BG.Feature.PageContent.Controllers;
using BG.Feature.PageContent.Repositories;
using BG.Feature.PageContent.Services;
using Microsoft.Extensions.DependencyInjection;
using Sitecore.DependencyInjection;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace BG.Feature.PageContent
{
    [ExcludeFromCodeCoverage]
    public class ServiceConfigurator : IServicesConfigurator
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Configure(IServiceCollection serviceCollection)
        {
            serviceCollection.AddScoped(typeof(IPageContentRepository), typeof(PageContentRepository));

            serviceCollection.AddScoped(typeof(ICarouselCardsService), typeof(CarouselCardsService));
            serviceCollection.AddTransient(typeof(CarouselCardsController));

            serviceCollection.AddScoped(typeof(IImageCarouselService), typeof(ImageCarouselService));
            serviceCollection.AddTransient(typeof(ImageCarouselController));

            serviceCollection.AddScoped(typeof(IStatisticsComponentService), typeof(StatisticsComponentService));
            serviceCollection.AddTransient(typeof(StatisticsComponentController));

            serviceCollection.AddScoped(typeof(IBoardOfDirectorsService), typeof(BoardOfDirectorsService));
            serviceCollection.AddTransient(typeof(BoardOfDirectorsController));

            serviceCollection.AddScoped(typeof(ISimpleContentCardsService), typeof(SimpleContentCardsService));
            serviceCollection.AddTransient(typeof(SimpleContentCardsController));

            serviceCollection.AddScoped(typeof(IAccordionService), typeof(AccordionService));
            serviceCollection.AddTransient(typeof(AccordionController));

            serviceCollection.AddScoped(typeof(IShowcaseService), typeof(ShowcaseService));
            serviceCollection.AddTransient(typeof(ShowcaseController));

            serviceCollection.AddScoped(typeof(ITimelineCardsService), typeof(TimelineCardsService));
            serviceCollection.AddTransient(typeof(TimelineCardsController));

            serviceCollection.AddScoped(typeof(IEventsCalendarService), typeof(EventsCalendarService));
            serviceCollection.AddTransient(typeof(EventsCalendarController));

            serviceCollection.AddScoped(typeof(IGenericNewsService), typeof(GenericNewsService));
            serviceCollection.AddTransient(typeof(GenericNewsController));

            serviceCollection.AddScoped(typeof(IStraplineService), typeof(StraplineService));
            serviceCollection.AddTransient(typeof(StraplineController));

            serviceCollection.AddScoped(typeof(IDownloadContentCardService), typeof(DownloadContentCardService));
            serviceCollection.AddTransient(typeof(DownloadContentCardController));

            serviceCollection.AddScoped(typeof(ITravelTimelineCardsService), typeof(TravelTimelineCardsService));
            serviceCollection.AddTransient(typeof(TravelTimelineCardsController));

            serviceCollection.AddScoped(typeof(IMarketingMediaCardService), typeof(MarketingMediaCardService));
            serviceCollection.AddTransient(typeof(MarketingMediaCardController));

            serviceCollection.AddScoped(typeof(IHomeviewWidgetService), typeof(HomeviewWidgetService));
            serviceCollection.AddTransient(typeof(HomeviewWidgetController));
        }
    }
}