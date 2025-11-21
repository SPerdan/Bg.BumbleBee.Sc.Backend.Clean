using BG.Feature.Developments.Models;
using BG.Feature.Developments.Models.PropertiesSearch;
using BG.Foundation.JsonResults.Models.TableConfigurations;
using Sitecore.Data;
using Sitecore.Data.Items;
using System.Collections.Generic;

namespace BG.Feature.Developments.Services
{
    public interface IPropertiesService
    {
        ITableData<PropertyData> PropertiesTableData(IEnumerable<PropertyItem> propertyItems, string dataSourcePageId, int noOfItemsPerPage);
        PropertyImageCarousel GetImageCarouselData(ID developmentId, ID propertyId);
        string GetPropertiesPriceRange(IEnumerable<PropertyItem> propertiesItems, bool excludeReservedForPrice = false);
        string GetPropertyPrice(PropertyItem propertiesItems);
        Item GetRelatedPhasePage(string dynamicsPhaseId);
        PropertyDescription GetPropertyDescription(ID propertyId, ID developmentPageId);
        PropertyFeatureArticle GetPropertyFeatureArticle(ID developmentPageId, ID propertyId);
        PropertyTradingStandardsInformation GetTradingStandardsInformation(ID propertyId, Item currentItem);
        List<Item> GetPortalFeedPropertyHeader(ID propertyId);
    }
}
