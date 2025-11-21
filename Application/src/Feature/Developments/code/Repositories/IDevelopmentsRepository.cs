using BG.Feature.Developments.Models;
using BG.Feature.Developments.Models.AvailableUnits;
using BG.Feature.Developments.Models.DevelopmentsSearchPage;
using BG.Feature.Developments.Models.LocalArea;
using BG.Feature.Developments.Models.PropertiesSearch;
using BG.Foundation.AzureSearch.Models.GeoLocation;
using BG.Foundation.BumbleBeeScSettings.Models;
using BG.Foundation.BumbleBeeScSettings.Models.Development;
using BG.Foundation.BumbleBeeScSettings.Repositories;
using BG.Foundation.JsonResults.Models.TableConfigurations;
using Sitecore.Data;
using Sitecore.Data.Items;
using Sitecore.Layouts;
using System.Collections.Generic;

namespace BG.Feature.Developments.Repositories
{
    public interface IDevelopmentsRepository : IBaseSitecoreRepository
    {
        LocalAreaItem GetLocalAreaItems(string componentDataSourceId, Item developmentPageItem, string propertyLatitude = null, string propertyLongitude = null);

        AvailableUnitsKey GetKeyItem(Item currentItem);

        AvailableUnitsItem GetUnitItem(Item currentItem);

        Item GetSource(string componentDataSourceId);

        Phase GetPhase(Item item);

        IEnumerable<Item> GetSiblingPhases(Item item);

        ViewButton GetPropertyButton(PropertyItem propertyItem, Item dataSource);

        IEnumerable<Item> GetImageCarouselRenderingSlides(RenderingReference rendering);

        Item GetRenderingDataSourceItem(string fallbackPath = "");

        IEnumerable<Item> GetSearchBarFilters(string filterFolderPath);

        DevelopmentsConfiguration GetMapPinIcons(string itemPath);

        DevelopmentItem PopulateDevelopmentItemStep1(Item developmentPageItem, bool returnBrandData = true);

        DevelopmentItem PopulateDevelopmentItemStep2(DevelopmentItem developmentItem, Item developmentPageItem);

        LocationCoordinates GetDevelopmentCoordinates();

        DevelopmentBaseData GetDevelopmentBaseData(Item developmentPage);

        string GetDevelopmentUrl(ID developmentId);

        DevelopmentLogo GetDevelopmentLogo(Item developmentPage);

        DevelopmentTheme GetDevelopmentTheme(Item developmentPage);

        DevelopmentTheme GetPropertyTheme(Item developmentPage, Item phasePage);

        string GetFieldValue(Item currentPage, ID field);

        DevelopmentBaseData GetRecentlyViewedDevelopment(Item developmentPage);

        IEnumerable<ID> GetRecentlyViewedDevelopmentListFromCookie(string currentDevelopmentId);

        CommercialUnitItem PopulateCommercialUnitItemDetails(Item commercialUnitPageItem);

        PropertyEnergyEfficiencyRating GetPropertyEnergyEfficiencyRatingData(string currentPropertyEnergyEfficiencyRating, Item currentPage);

        FindCallShare GetFindCallShare(string developmentId);

        Item GetPropertyFloorPlanMediaFolder(ID propertyId);

        PropertyDescription GetPropertyDescription(ID pageId);

        PropertyDescriptionConfiguration GetPropertyDescriptionConfiguration(string propertyCode, string siteCode);

        PropertyFeatureArticle GetPropertyFeatureArticle(string siteCode, string propertyCode);

        string GetPropertyDescriptionLabel(Item propertyItem, Item patternLabel, ref string type);

        IDictionary<string, string> GetHeadings(string path);

        TableActionsData GetTableActionsData(string url = "", string id = "", bool displayViewButton = true, string type = "");

        Item GetMarketingTrackingItem(ID marketingTrackingId);

        string GetMarketingTrackingValues(Item marketingTrackingItem);

        string GetPropertyUrl(PropertyItem propertyItem, Models.DevelopmentsSearch.DevelopmentItem developmentItem);

        string GetPropertyUrl(PropertyItem propertyItem, Item developmentItem);

        string GetDevelopmentBrandName(Item development);

        DevelopmentItemForFeed GetDevelopmentForFeed(Item developmentItem);

        string SearchDevelopmentStatusById(string developmentId);

        List<Item> GetDevelopmentTownAndCounty(Item development);

        string GetDevelopmentPostCode(string address);

        string GetCitySectionTitleHref(IEnumerable<string> developmentIds);

        string GetCountySectionTitleHref(ID countyPageId);
    }
}