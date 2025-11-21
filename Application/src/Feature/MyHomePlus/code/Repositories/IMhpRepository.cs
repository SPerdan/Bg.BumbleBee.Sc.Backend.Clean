using BG.Feature.MyHomePlus.Models.ConstructionProgress;
using BG.Feature.MyHomePlus.Models.Developments;
using BG.Feature.MyHomePlus.Models.Guide;
using BG.Feature.MyHomePlus.Models.Properties;
using BG.Foundation.AzureSearch.Models.PropertiesSearch;
using BG.Foundation.BumbleBeeScSettings.Models.Development;
using BG.Foundation.BumbleBeeScSettings.Repositories;
using BG.Foundation.ExternalWebAPI.Models;
using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels;
using Sitecore.Data;
using Sitecore.Data.Items;
using System.Collections.Generic;

namespace BG.Feature.MyHomePlus.Repositories
{
    public interface IMhpRepository : IBaseSitecoreRepository
    {
		DevelopmentItem PopulateDevelopmentItem(Item developmentPageItem);
        DevelopmentTheme GetDevelopmentTheme(Item developmentPage);
        DevelopmentLogo GetLogo(Item page, ID imageFieldId);
        IEnumerable<PropertyData> GetPropertiesData(ID developmentId, IDictionary<string, string> headings,
            IEnumerable<UserProperty> userProperties, IEnumerable<PropertySearchResultItem> searchProperties);
        IDictionary<string, string> GetHeadings(string path);
        ConstructionProgressFilters GetFiltersValues();
        IEnumerable<ConstructionProgressArticle> GetArticles(int filterType, string filterValue, string cpId);
        void GetIconPath(AdminPlusDocument data);
        AdminPlusProperty GetFilingCabinetItems(string siteCode, string plotCode, string categoryType = "");
        List<Item> GetAllTabItems();
        string GetComponentTitle();
        string GetFilingCabinetCategory(string type = "");
        string GetUserEmail();
        GuideModel GetGuide();
        AdminPlusProperty GetOptionAndChoicesForProperty(string userEmail, string siteCode, string plotCode, string marketingNumber = "");
        string GetPropertySiteCode(Item propertyPage);
        string GetPropertyPlotCode(Item propertyPage);
        string GetPropertyMarketingNumber(Item propertyPage);
        Item GetMhpDynamicPage(string settingName);
        string GetFinalHtmlText(string text, IDictionary<string, string> replacements);
        string GetContactTeamUrl(Item developmentItem);
        bool IsPropertyUserRoleAPurchaser(string siteCode, string plotCode);
    }
}