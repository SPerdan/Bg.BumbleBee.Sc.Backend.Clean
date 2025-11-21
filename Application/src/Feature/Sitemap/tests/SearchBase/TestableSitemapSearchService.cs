using BG.Feature.Sitemap.Models;
using BG.Feature.Sitemap.Services;
using NSubstitute;
using Sitecore.ContentSearch;
using System.Collections.Generic;
using System.Linq;

namespace BG.Feature.Sitemap.Tests.SearchBase
{
    public class TestableSitemapSearchService : SitemapSearchService
    {
        private IEnumerable<SitemapSearchResultItem> Items { get; }
        public TestableSitemapSearchService(IEnumerable<SitemapSearchResultItem> items)
        {
            Items = items;
        }

        protected override IProviderSearchContext GetSearchContext(SitecoreIndexableItem item)
        {
            var queryable = new SearchProviderQueryable<SitemapSearchResultItem>(Items.AsQueryable());

            var searchContext = Substitute.For<IProviderSearchContext>();
            searchContext.GetQueryable<SitemapSearchResultItem>().ReturnsForAnyArgs(queryable);

            return searchContext;
        }
    }
}
