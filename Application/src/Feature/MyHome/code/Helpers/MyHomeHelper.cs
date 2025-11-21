using BG.Foundation.BumbleBeeScSettings.Extensions;
using Sitecore.Configuration;
using System.Linq;

namespace BG.Feature.MyHome.Helpers
{
    public static class MyHomeHelper
    {
        public static string GetSearchFilterPriceText(string priceValue)
        {
            var filtersPath = Settings.GetSetting(Constants.SavedSearchesAndSearchHistory.SearchFilterPrices);
            var searchFilterItems = ItemExtensions.GetItemByPath(filtersPath, false)?.Children;
            var filterText = string.Empty;

            if (searchFilterItems == null || !searchFilterItems.Any())
            {
                return filterText;
            }

            var filterItem = searchFilterItems.FirstOrDefault(q =>
                q.Fields[Foundation.BaseTemplates.Templates.SettingItemMultipleValues.Fields.SettingValue].Value
                    .Equals(priceValue));
            filterText = filterItem?.Fields[Foundation.BaseTemplates.Templates.SettingItemMultipleValues.Fields.SettingText]?.Value;

            return filterText;
        }
    }
}