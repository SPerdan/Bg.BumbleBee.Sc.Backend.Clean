using BG.Foundation.AzureSearch.Models.AzureSearch;
using Sitecore.ContentSearch;
using Sitecore.Data;
using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.AzureSearch.Models.PropertiesSearch
{
    [ExcludeFromCodeCoverage]
    public class PropertySearchResultItem : IndexedItem
    {
        [IndexField(Constants.IndexFields.PropertySiteCode)]
        public string SiteCode { get; set; }

        [IndexField(Constants.IndexFields.PropertyPlotCode)]
        public string PlotCode { get; set; }

        [IndexField(Constants.IndexFields.PropertyMarketingNumber)]
        public string MarketingNumber { get; set; }

        [IndexField(Constants.IndexFields.ItemId)]
        public ID PropertyId { get; set; }

        [IndexField(Constants.IndexFields.IsFallback)]
        public bool IsFallback { get; set; }

        [IndexField(Constants.IndexFields.DomainUrl)]
        public string DomainUrl { get; set; }
    }
}