using BG.Feature.Developments.Models.DevelopmentsSearch;
using Sitecore.ContentSearch;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Developments.Models.CollectionMapsSearch
{
    [ExcludeFromCodeCoverage]
    public class CollectionMapsSearchResultItem : BaseSearchResultItem
    {
        [IndexField(Constants.IndexFields.CollectionPropertyMapID)]
        public string CollectionPropertyMapID { get; set; }

        [IndexField(Constants.IndexFields.CollectionId)]
        public string CollectionId { get; set; }

        [IndexField(Constants.IndexFields.PropertyId)]
        public string PropertyId { get; set; }

    }
}