using BG.Foundation.AzureSearch.Models.AzureSearch;
using Sitecore.ContentSearch;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.GlobalSearch.Models
{
    [ExcludeFromCodeCoverage]
    public class GlobalSearchResultItem : IndexedItem
    {
        [IndexField(Constants.IndexFields.IncludeInSearchResultsAndSitemap)]
        public bool IncludeInSearchResultsAndSitemap { get; set; }

        [IndexField(Constants.IndexFields.ShortDescription)]
        public string ShortDescription { get; set; }

        [IndexField(Constants.IndexFields.ItemUrl)]
        public string ItemUrl { get; set; }

        [IndexField(Constants.IndexFields.IsPublic)]
        public bool IsPublic { get; set; }

        [IndexField(Constants.IndexFields.WhitelistIp)]
        public string WhitelistIp { get; set; }

        [IndexField(Constants.IndexFields.Description)]
        public string Description { get; set; }

        [IndexField(Constants.IndexFields.GlobalSearchText)]
        public string GlobalSearchText { get; set; }
    }
}