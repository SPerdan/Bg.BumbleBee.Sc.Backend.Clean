using BG.Foundation.AzureSearch.Models.AzureSearch;
using Sitecore.ContentSearch;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.GenericPageGrid.Model
{
    [ExcludeFromCodeCoverage]
    public class GenericGridPageSearchResultItem : IndexedItem
    {
        [IndexField(Constants.IndexFields.Title)]
        public string Title { get; set; }

        [IndexField(Constants.IndexFields.Description)]
        public string Description { get; set; }

        [IndexField(Constants.IndexFields.Date)]
        public string Date { get; set; }

        [IndexField(Constants.IndexFields.UpdatedDate)]
        public string UpdatedDate { get; set; }

        [IndexField(Constants.IndexFields.Url)]
        public override string Url { get; set; }
    }
}