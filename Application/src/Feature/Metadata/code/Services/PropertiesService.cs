using BG.Feature.Metadata.Models.PropertiesSearch;
using BG.Feature.Metadata.Repositories;
using Sitecore.Data;
using Sitecore.Data.Items;
using BG.Feature.Developments.Metadata.PropertiesSearch;
using BG.Foundation.AzureSearch.Services.DynamicsSearch.Phase;

namespace BG.Feature.Metadata.Services
{
    public class PropertiesService : IPropertiesService
    {
        private readonly IDevelopmentsRepository _metadataDevelopmentsRepository;
        private readonly IPropertiesSearchService _metadataPropertiesSearchService;
        private readonly IDynamicsPhasesSearchService _dynamicsPhasesSearchService;

        public PropertiesService(IDevelopmentsRepository metadataDevelopmentsRepository, IPropertiesSearchService metadataPropertiesSearchService, IDynamicsPhasesSearchService dynamicsPhasesSearchService)
        {
            _metadataDevelopmentsRepository = metadataDevelopmentsRepository;
            _metadataPropertiesSearchService = metadataPropertiesSearchService;
            _dynamicsPhasesSearchService = dynamicsPhasesSearchService;
        }

        public string GetPropertyDescription(ID propertyId, ID developmentPageId)
        {
            var propertyPage = _metadataDevelopmentsRepository.GetItem(propertyId);
            if (propertyPage == null || propertyPage.TemplateID != Templates.DynamicsData.Property.ID)
            {
                return string.Empty;
            }

            var developmentPage = _metadataDevelopmentsRepository.GetItem(developmentPageId);
            if (developmentPage == null || developmentPage.TemplateID != Templates.Pages.DevelopmentPage.ID)
            {
                return string.Empty;
            }

            var propertyItem = _metadataPropertiesSearchService.GetPropertyById(new PropertiesQuery() { ItemId = propertyId });

            if (propertyItem == null)
            {
                return string.Empty;
            }

            Item phasePage = null;

            if (!string.IsNullOrWhiteSpace(propertyItem.PhaseId))
            {
                phasePage = _dynamicsPhasesSearchService.GetRelatedPhasePage(propertyItem.PhaseId);
            }

            return GetPropertyDescription(phasePage == null || phasePage.ID.IsNull ? developmentPageId : phasePage.ID, propertyItem);
        }

        private string GetPropertyDescription(ID pageId, PropertyItem propertyItem)
        {
            var title = _metadataDevelopmentsRepository.GetPropertyDescription(pageId);
            return string.Format(Constants.Property.TitleFormat, propertyItem.PropertyNumber, title);
        }
    }
}