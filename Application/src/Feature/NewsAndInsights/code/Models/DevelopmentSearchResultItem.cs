using Sitecore.ContentSearch;
using Sitecore.Data;
using System.Collections.Generic;

namespace BG.Feature.NewsAndInsights.Models
{
    public class DevelopmentSearchResultItem : NewsSearchResultItem
    {
        [IndexField(Constants.IndexFields.InspirationDevelopments)]
        public List<ID> InspirationDevelopments { get; set; }

        [IndexField(Constants.IndexFields.IsPinned)]
        public bool IsPinned { get; set; }

        [IndexField(Constants.IndexFields.IsBlog)]
        public bool IsBlog { get; set; }

        [IndexField(Constants.IndexFields.BlogImage)]
        public string BlogImage { get; set; }
    }
}