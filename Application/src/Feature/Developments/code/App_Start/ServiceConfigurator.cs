using BG.Feature.Developments.Controllers;
using BG.Feature.Developments.Repositories;
using BG.Feature.Developments.Services;
using Microsoft.Extensions.DependencyInjection;
using Sitecore.DependencyInjection;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace BG.Feature.Developments
{
    [ExcludeFromCodeCoverage]
    public class ServiceConfigurator : IServicesConfigurator
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Configure(IServiceCollection serviceCollection)
        {
            serviceCollection.AddScoped<IDevelopmentsRepository, DevelopmentsRepository>();
            serviceCollection.AddScoped<ILocalAreasService, LocalAreasService>();
            serviceCollection.AddTransient<LocalAreasController>();
            serviceCollection.AddScoped<IAvailableUnitsService, AvailableUnitsService>();
            serviceCollection.AddTransient<AvailableUnitsController>();
            serviceCollection.AddTransient<DevelopmentsController>();
            serviceCollection.AddScoped<IPhasesService, PhasesService>();
            serviceCollection.AddTransient<PhasesController>();
            serviceCollection.AddScoped<IPropertiesService, PropertiesService>();
            serviceCollection.AddTransient<PropertiesController>();
            serviceCollection.AddScoped<IDevelopmentsSearchPageService, DevelopmentsSearchPageService>();
            serviceCollection.AddTransient<DevelopmentsSearchPageController>();
            serviceCollection.AddScoped<IQuickAccessMenuService, QuickAccessMenuService>();
            serviceCollection.AddTransient<QuickAccessMenuController>();
            serviceCollection.AddScoped<IDevelopmentLogoService, DevelopmentLogoService>();
            serviceCollection.AddTransient<DevelopmentLogoController>();
            serviceCollection.AddScoped<IDevelopmentsSearchService, DevelopmentsSearchService>();
            serviceCollection.AddScoped<IPropertiesSearchService, PropertiesSearchService>();
            serviceCollection.AddTransient<DevelopmentsSearchController>();
            serviceCollection.AddScoped<IDevelopmentsService, DevelopmentsService>();
            serviceCollection.AddScoped<IRelatedDevelopmentsService, RelatedDevelopmentsService>();
            serviceCollection.AddTransient<RelatedDevelopmentsController>();
            serviceCollection.AddTransient<PropertyImageCarouselController>();
            serviceCollection.AddScoped<IRecentlyViewedDevelopmentsService, RecentlyViewedDevelopmentsService>();
            serviceCollection.AddTransient<RecentlyViewedDevelopmentsController>();
            serviceCollection.AddScoped<ICommercialUnitsSearchService, CommercialUnitsSearchService>();
            serviceCollection.AddTransient<PropertyTradingStandardsInformationController>();
            serviceCollection.AddScoped<IDynamicsPhasesSearchService, DynamicsPhasesSearchService>();
            serviceCollection.AddTransient<FindCallShareController>();
            serviceCollection.AddScoped<IFindCallShareService, FindCallShareService>();
            serviceCollection.AddTransient<RegisterInterestController>();
            serviceCollection.AddScoped<IRegisterInterestService, RegisterInterestService>();
            serviceCollection.AddTransient<PropertyFloorPlanController>();
            serviceCollection.AddScoped<IPropertyFloorPlanService, PropertyFloorPlanService>();
            serviceCollection.AddTransient<HighlightsDevelopmentsController>();
            serviceCollection.AddScoped<IHighlightsDevelopmentsService, HighlightsDevelopmentsService>();
            serviceCollection.AddTransient<SavedFavoritePropertiesController>();
            serviceCollection.AddScoped<ISavedFavoritePropertiesService, SavedFavoritePropertiesService>();
            serviceCollection.AddScoped<IPhasesSearchService, PhasesSearchService>();
            serviceCollection.AddTransient<IDevelopmentsNotificationsService, DevelopmentsNotificationsService>();
            serviceCollection.AddTransient<CollectionController>();
            serviceCollection.AddScoped<ICollectionMapsSearchService, CollectionMapsSearchService>();
            serviceCollection.AddTransient<PropertyVirtualTourContentCardController>();
            serviceCollection.AddScoped<IPropertyVirtualTourContentCardService, PropertyVirtualTourContentCardService>();
            serviceCollection.AddScoped<IPropertyVirtualTourContentCardRepository, PropertyVirtualTourContentCardRepository>();
            serviceCollection.AddScoped<IPreloadDevelopmentsService, PreloadDevelopmentsService>();
            serviceCollection.AddTransient<PreloadDevelopmentsController>();
            serviceCollection.AddTransient<HomeviewsBannerController>();
            serviceCollection.AddScoped<IHomeviewsBannerService, HomeviewsBannerService>();
            serviceCollection.AddTransient(typeof(OwnNewFormController));
            serviceCollection.AddScoped(typeof(IOwnNewFormService), typeof(OwnNewFormService));
            serviceCollection.AddScoped<ISendNotificationEmailService, SendNotificationEmailService>();
            serviceCollection.AddTransient(typeof(NotificationEmailController));
        }
    }
}