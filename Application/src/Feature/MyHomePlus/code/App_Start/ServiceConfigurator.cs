using BG.Feature.MyHomePlus.Controllers;
using BG.Feature.MyHomePlus.Controllers.ApiControllers;
using BG.Feature.MyHomePlus.Repositories;
using BG.Feature.MyHomePlus.Repositories.ApiRepositories;
using BG.Feature.MyHomePlus.Services;
using BG.Feature.MyHomePlus.Services.ApiServices;
using Microsoft.Extensions.DependencyInjection;
using Sitecore.DependencyInjection;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace BG.Feature.MyHomePlus
{
    [ExcludeFromCodeCoverage]
    public class ServiceConfigurator : IServicesConfigurator
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Configure(IServiceCollection serviceCollection)
        {
	        serviceCollection.AddScoped<IMhpRepository, MhpRepository>();
	        serviceCollection.AddScoped<IMhpDevelopmentsService, MhpDevelopmentsService>();
	        serviceCollection.AddScoped<IMhpDevelopmentsSearchService, MhpDevelopmentsSearchService>();
            serviceCollection.AddScoped<IMhpPropertiesService, MhpPropertiesService>();
            serviceCollection.AddScoped<IMhpConstructionProgressService, MhpConstructionProgressService>();
	        serviceCollection.AddTransient<MhpDevelopmentsSearchController>();
	        serviceCollection.AddTransient<MhpDevelopmentController>();
            serviceCollection.AddTransient<MhpPropertiesSearchController>();
            serviceCollection.AddScoped<IMhpDevelopmentAndPropertyDescriptionService, MhpDevelopmentAndPropertyDescriptionService>();
            serviceCollection.AddTransient<MhpDevelopmentAndPropertyDescriptionController>();
            serviceCollection.AddTransient<MhpConstructionProgressController>();
            serviceCollection.AddTransient<MhpApiPropertiesController>();
            serviceCollection.AddScoped<IMhpApiPropertiesService, MhpApiPropertiesService>();
            serviceCollection.AddScoped<IMhpApiRepository, MhpApiRepository>();
            serviceCollection.AddTransient<MhpApiDevelopmentController>();
            serviceCollection.AddScoped<IMhpApiDevelopmentService, MhpApiDevelopmentService>();
            serviceCollection.AddTransient<MhpBuyingProcessController>();
            serviceCollection.AddScoped<IMhpBuyingProcessService, MhpBuyingProcessService>();
            serviceCollection.AddTransient<MhpFilingCabinetController>();
            serviceCollection.AddScoped<IMhpFilingCabinetService, MhpFilingCabinetService>();
            serviceCollection.AddTransient<MhpBuyingGuideController>();
            serviceCollection.AddTransient<MhpLivingGuideController>();
            serviceCollection.AddScoped<IMhpGuideService, MhpGuideService>();
            serviceCollection.AddScoped<IMhpPropertyOptionUpgradesBuyingLivingService, MhpPropertyOptionUpgradesBuyingLivingService>();
            serviceCollection.AddTransient<MhpPropertyOptionUpgradesBuyingLivingController>();
            serviceCollection.AddTransient<MhpOptionsAndChoicesController>();
            serviceCollection.AddScoped<IMhpOptionsAndChoicesService, MhpOptionsAndChoicesService>();
            serviceCollection.AddTransient<MhpUpgradesController>();
            serviceCollection.AddScoped<IMhpUpgradesService, MhpUpgradesService>();
            serviceCollection.AddTransient<MhpPropertyController>();
            serviceCollection.AddScoped<IMhpPropertyService, MhpPropertyService>();
        }
    }
}