using BG.Foundation.AzureSearch.Models.AzureSearch;
using Sitecore.ContentSearch;
using Sitecore.Data;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.NewsAndInsights.Models
{
    [ExcludeFromCodeCoverage]
    public class NewsSearchResultItem : IndexedItem, INewsSearchResultItem
    {
        [IndexField(Constants.IndexFields.NewsId)]
        public ID NewsId { get; set; }

        [IndexField(Constants.IndexFields.UpdatedDate)]
        public DateTime UpdatedDate { get; set; }

        // Facets
        [IndexField(Constants.IndexFields.ContentTypeId)]
        public ID ContentTypeId { get; set; }

        // This field was needed for Facets. The field in Sitecore is a DropLink and it was indexed as string in Azure
        // Because of this, the ContentTypeId was not added as a Facet Category
        [IndexField(Constants.IndexFields.ContentTypes)]
        public List<ID> ContentTypes { get; set; }

        [IndexField(Constants.IndexFields.HasTypes)]
        public bool HasTypes { get; set; }

        [IndexField(Constants.IndexFields.Brands)]
        public List<ID> Brands { get; set; }

        [IndexField(Constants.IndexFields.HasBrands)]
        public bool HasBrands { get; set; }

        [IndexField(Constants.IndexFields.Developments)]
        public List<ID> Developments { get; set; }

        [IndexField(Constants.IndexFields.Categories)]
        public List<ID> Categories { get; set; }

        [IndexField(Constants.IndexFields.HasCategories)]
        public bool HasCategories { get; set; }

        //Rss Feed Fields
        [IndexField(Constants.IndexFields.NewsImageDetails)]
        public string NewsImageDetails { get; set; }

        [IndexField(Constants.IndexFields.NewsTitle)]
        public string NewsTitle { get; set; }

        [IndexField(Constants.IndexFields.NewsDescription)]
        public string NewsDescription { get; set; }

        [IndexField(Constants.IndexFields.NewsArticleUrl)]
        public string NewsArticleUrl { get; set; }
    }
}