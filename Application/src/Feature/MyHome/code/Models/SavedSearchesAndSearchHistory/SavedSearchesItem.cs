using BG.Feature.MyHome.Helpers;
using BG.Foundation.EntityFramework.Models;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace BG.Feature.MyHome.Models.SavedSearchesAndSearchHistory
{
    [ExcludeFromCodeCoverage]
    public class SavedSearchesItem
    {
        public string Id { get; set; }
        public string SavedSearchesDate { get; set; }
        public SavedSearchesAlerts SavedSearchesAlerts { get; set; }
        public string SavedSearchesPrice { get; set; }
        public string SavedSearchesPropertyType { get; set; }
        public string SavedSearchesBedrooms { get; set; }
        public string SavedSearchesLocation { get; set; }

        public SavedSearchesItem(SavedSearches savedSearches)
        {
            Id = savedSearches.Id.ToString();
            SavedSearchesDate = savedSearches.DateCreated.ToString("dd MMMM yyyy", CultureInfo.InvariantCulture);
            SavedSearchesLocation = savedSearches.SearchText;
            SavedSearchesPrice = MyHomeHelper.GetSearchFilterPriceText(savedSearches.Price);
            SavedSearchesPropertyType = savedSearches.PropertyType;
            SavedSearchesBedrooms = savedSearches.Bedrooms.ToString();
        }
    }
}