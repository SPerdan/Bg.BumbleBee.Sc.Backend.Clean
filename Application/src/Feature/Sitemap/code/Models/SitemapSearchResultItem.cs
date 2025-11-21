using BG.Foundation.AzureSearch.Models.AzureSearch;
using Sitecore.ContentSearch;
using System;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Sitemap.Models
{
    [ExcludeFromCodeCoverage]
    public class SitemapSearchResultItem : IndexedItem
    {
        [IndexField(Constants.IndexFields.ChangeFreq)]
        public string ChangeFreq { get; set; }

        [IndexField(Constants.IndexFields.Priority)]
        public string Priority { get; set; }

        [IndexField(Constants.IndexFields.LastModified)]
        public DateTime LastModified { get; set; }

        [IndexField(Constants.IndexFields.ItemUrl)]
        public string ItemUrl { get; set; }

        [IndexField(Constants.IndexFields.IncludeInSearchResultsAndSitemap)]
        public bool IncludeInSearchResultsAndSitemap { get; set; }
    }
}