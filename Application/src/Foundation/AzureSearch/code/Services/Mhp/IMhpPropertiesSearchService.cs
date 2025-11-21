using BG.Foundation.AzureSearch.Models.ApiModels;
using BG.Foundation.AzureSearch.Models.PropertiesSearch;
using Sitecore.Data.Items;
using System.Collections.Generic;

namespace BG.Foundation.AzureSearch.Services.Mhp
{
    public interface IMhpPropertiesSearchService
    {
        IEnumerable<PropertyApiItem> GetProperties(IPropertiesQuery query, out int hits);
        ExtendedPropertyApiModel GetProperty(IPropertiesQuery query);
        List<PropertySearchResultItem> SearchDevelopmentProperties(IPropertiesQuery query);
        List<PropertySearchResultItem> SearchDevelopmentProperties(IPropertiesQuery query, out int count);
        Item GetPropertyItem(IPropertiesQuery query);
    }
}
