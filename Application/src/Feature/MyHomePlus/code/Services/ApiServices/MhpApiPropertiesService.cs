using BG.Foundation.AzureSearch.Models.ApiModels;
using BG.Foundation.AzureSearch.Models.PropertiesSearch;
using BG.Foundation.AzureSearch.Services.Mhp;
using Sitecore;
using System.Collections.Generic;

namespace BG.Feature.MyHomePlus.Services.ApiServices
{
    public class MhpApiPropertiesService : IMhpApiPropertiesService
    {
        private readonly IMhpPropertiesSearchService _mhpSearchService;

        public MhpApiPropertiesService(IMhpPropertiesSearchService mhpSearchService)
        {
            _mhpSearchService = mhpSearchService;
        }

        public IEnumerable<PropertyApiItem> GetProperties(IPropertiesQuery query, out int hits)
        {
            IEnumerable<PropertyApiItem> properties;
            if (query?.Language == null || query.Language == Context.Language)
            {
                properties = _mhpSearchService.GetProperties(query, out int totalSearchResults);
                hits = totalSearchResults;

                return properties;
            }

            using (new Sitecore.Globalization.LanguageSwitcher(query.Language))
            {
                properties = _mhpSearchService.GetProperties(query, out var totalSearchResults);
                hits = totalSearchResults;
            }

            return properties;
        }

        public ExtendedPropertyApiModel GetProperty(IPropertiesQuery query)
        {
            if (query.Language == null || query.Language == Context.Language)
            {
                return _mhpSearchService.GetProperty(query);
            }

            using (new Sitecore.Globalization.LanguageSwitcher(query.Language))
            {
                return _mhpSearchService.GetProperty(query);
            }
        }
    }
}