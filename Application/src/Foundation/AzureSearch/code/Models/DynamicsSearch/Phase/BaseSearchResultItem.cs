using BG.Foundation.AzureSearch.Models.AzureSearch;
using Sitecore.ContentSearch;
using Sitecore.Data;
using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.AzureSearch.Models.DynamicsSearch.Phase
{
    [ExcludeFromCodeCoverage]
    public class BaseSearchResultItem : IndexedItem
    {
        [IndexField(Constants.IndexFields.ItemId)]
        public ID PageId { get; set; }
    }
}