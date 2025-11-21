using BG.Foundation.AzureSearch.Models.AzureSearch;
using Sitecore.ContentSearch;
using Sitecore.Data;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Developments.Models.DevelopmentsSearchPage
{
    [ExcludeFromCodeCoverage]
    public class DevelopmentSearchPageResultItem : IndexedItem
    {
        [IndexField(Constants.IndexFields.ItemId)]
        public ID DevelopmentId { get; set; }

        [IndexField(Constants.IndexFields.DevelopmentLatitude)]
        public string DevelopmentLatitude { get; set; }

        [IndexField(Constants.IndexFields.DevelopmentLongitude)]
        public string DevelopmentLongitude { get; set; }

        [IndexField(Constants.IndexFields.Status)]
        public string DevelopmentStatus { get; set; }

        [IndexField(Constants.IndexFields.DevelopmentMinPrice)]
        public double DevelopmentMinPrice { get; set; }

        [IndexField(Constants.IndexFields.DevelopmentMaxPrice)]
        public double DevelopmentMaxPrice { get; set; }

        [IndexField(Constants.IndexFields.DevelopmentPropertyTypes)]
        public List<string> DevelopmentPropertyTypes { get; set; }

        [IndexField(Constants.IndexFields.DynamicsDevelopmentId)]
        public string DynamicsDevelopmentId { get; set; }

        [IndexField(Constants.IndexFields.ParsedDevelopmentName)]
        public string ParsedDevelopmentName { get; set; }
    }
}