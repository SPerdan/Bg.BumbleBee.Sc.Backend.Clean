using BG.Foundation.AzureSearch.Models.AzureSearch;
using Sitecore.ContentSearch;
using Sitecore.Data;
using System;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Awards.Models
{
    [ExcludeFromCodeCoverage]
    public class AwardsSearchResultItem : IndexedItem
    {
        [IndexField(Constants.IndexFields.AwardId)]
        public ID AwardId { get; set; }

        [IndexField(Constants.IndexFields.AwardDate)]
        public DateTime AwardDate { get; set; }
    }
}