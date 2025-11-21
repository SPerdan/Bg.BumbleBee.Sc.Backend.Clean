using BG.Foundation.AzureSearch.Models.AzureSearch;
using Sitecore.ContentSearch;
using Sitecore.Data;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.MyHomePlus.Models.DevelopmentsSearch
{
    [ExcludeFromCodeCoverage]
    public class DevelopmentsSearchResultItem : IndexedItem
    {
        [IndexField(Constants.IndexFields.DynamicsDevelopmentId)]
        public string DynamicsDevelopmentId { get; set; }
        [IndexField(Constants.IndexFields.ItemId)]
        public ID DevelopmentId { get; set; }
    }
}