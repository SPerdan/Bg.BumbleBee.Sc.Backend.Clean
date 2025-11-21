using BG.Foundation.AzureSearch.Models.AzureSearch;
using Sitecore.ContentSearch;
using Sitecore.Data;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Developments.Models.DevelopmentsSearch
{
    [ExcludeFromCodeCoverage]
    public class BaseSearchResultItem : IndexedItem
    {
        [IndexField(Constants.IndexFields.ItemId)]
        public ID PageId { get; set; }
    }
}