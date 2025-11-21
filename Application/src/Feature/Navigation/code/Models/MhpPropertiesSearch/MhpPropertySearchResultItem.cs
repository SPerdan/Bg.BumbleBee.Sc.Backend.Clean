using BG.Foundation.AzureSearch.Models.AzureSearch;
using Sitecore.ContentSearch;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Navigation.Models.MhpPropertiesSearch
{
    [ExcludeFromCodeCoverage]
    public class MhpPropertySearchResultItem : IndexedItem
    {
        [IndexField(Constants.IndexFields.PropertySiteCode)]
        public string PropertySiteCode { get; set; }

        [IndexField(Constants.IndexFields.PropertyPlotCode)]
        public string PropertyPlotCode { get; set; }
    }
}