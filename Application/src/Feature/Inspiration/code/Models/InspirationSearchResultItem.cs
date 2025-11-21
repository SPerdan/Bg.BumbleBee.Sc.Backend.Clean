using BG.Foundation.AzureSearch.Models.AzureSearch;
using Sitecore.ContentSearch;
using Sitecore.Data;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Inspiration.Models
{
    [ExcludeFromCodeCoverage]
    public class InspirationSearchResultItem : IndexedItem, IInspirationSearchResultItem
    {
        [IndexField(Constants.IndexFields.HasInspirationCategories)]
        public bool HasInspirationCategories { get; set; }

        [IndexField(Constants.IndexFields.HasInspirationDevelopments)]
        public bool HasInspirationDevelopments { get; set; }

        [IndexField(Constants.IndexFields.InspirationArticleId)]
        public ID InspirationArticleId { get; set; }

        [IndexField(Constants.IndexFields.InspirationCategories)]
        public List<ID> InspirationCategories { get; set; }

        [IndexField(Constants.IndexFields.InspirationDescription)]
        public string InspirationDescription { get; set; }

        [IndexField(Constants.IndexFields.InspirationDevelopments)]
        public List<ID> InspirationDevelopments { get; set; }

        [IndexField(Constants.IndexFields.InspirationImageDetails)]
        public string InspirationImageDetails { get; set; }

        [IndexField(Constants.IndexFields.InspirationTitle)]
        public string InspirationTitle { get; set; }

        [IndexField(Constants.IndexFields.UpdatedDate)]
        public DateTime UpdatedDate { get; set; }
    }
}