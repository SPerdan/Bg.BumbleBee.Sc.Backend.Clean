using BG.Feature.Metadata.Models.DevelopmentsSearch;
using Sitecore.ContentSearch;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Metadata.Models.PropertiesSearch
{
    [ExcludeFromCodeCoverage]
    public class PropertiesSearchResultItem : BaseSearchResultItem
    {
        [IndexField(Constants.IndexFields.PropertyId)]
        public string PropertyId { get; set; }

        [IndexField(Constants.IndexFields.PropertyNumber)]
        public string PropertyNumber { get; set; }

        [IndexField(Constants.IndexFields.PhaseId)]
        public string PhaseId { get; set; }
    }
}