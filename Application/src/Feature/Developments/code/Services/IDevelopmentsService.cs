using BG.Feature.Developments.Models;
using BG.Feature.Developments.Models.DevelopmentsSearchPage;
using BG.Feature.Developments.Models.PropertiesSearch;
using BG.Foundation.BumbleBeeScSettings.Models.Development;
using Sitecore.Data.Items;
using System.Collections.Generic;
using Sitecore.Data;
using Sitecore.ExperienceForms.Processing;

namespace BG.Feature.Developments.Services
{
    public interface IDevelopmentsService
    {
        Item GetDevelopmentPageSitecoreItem(ID developmentId);

        DevelopmentItem GetDevelopmentById(string developmentId, string statusList, string developmentStatus, bool returnBrandData = true);

        Item GetRelatedDynamicsItem(string dataSourcePageId);

        Item GetRelatedDynamicsItem(ID dataSourcePageId);

        Item GetRelatedDynamicsItem(Item dataSourcePage);

        CommercialUnitItem GetCommercialUnitById(string commercialUnitId);

        DevelopmentTheme GetDevelopmentTheme(Item item, string developmentId, string propertyId);

        DevelopmentDescription GetDevelopmentDescription();

        DevelopmentsSearchBar GetDevelopmentsSearchBar();

        DevelopmentsConfiguration GetDevelopmentsMapPinIcons();

        DevelopmentsSearchBar GetDevelopmentsSearchResultItems();

        void AddToSearchHistory(string location = "", string price = "", string propertyType = "", string bedrooms = "", decimal latitude = decimal.Zero, decimal longitude = decimal.Zero, string boundaryEntityType = "");

        void SetFeedbackMessageSession(bool isPositive = true);

        IEnumerable<string> GetPropertiesTypes(IEnumerable<PropertyItem> propertyItems, string developmentsStatus = "", string listStatus = "");

        string GetDevelopmentPropertyTypes(string statusList, string developmentStatus, Item relatedDynamicsItem);

        string GetDevelopmentPropertyTypes(string statusList, string developmentStatus, IPropertiesQuery query);

        string GetDevelopmentPriceRange(string statusList, Item relatedDynamicsItem, out int count, bool excludeReserved = true, bool excludeReservedForPrice = false);

        string GetDevelopmentPriceRange(string statusList, IPropertiesQuery query, out int count, bool excludeReserved = true, bool excludeReservedForPrice = false);

        PriceRange GetDevelopmentPriceMinMax(string statusList, Item relatedDynamicsItem, out int count, bool excludeReserved = true, bool excludeReservedForPrice = false);

        PriceRange GetDevelopmentPriceMinMax(string statusList, IPropertiesQuery query, out int count, bool excludeReserved = true, bool excludeReservedForPrice = false);

        DevelopmentItemForFeed GetDevelopmentForFeed(ID developmentItemId, string status);

        bool IsDevelopmentCompleted();

        string GetMarketingTrackingData(ID marketingTrackingId);

        string GetMarketingTrackingData(FormSubmitContext formSubmitContext);

        IEnumerable<Item> GetBedrooms();

        IEnumerable<Item> GetPrices();

        IEnumerable<Item> GetPropertyTypes();
    }
}