using BG.Feature.NewsAndInsights.Models;
using BG.Feature.NewsAndInsights.Repositories;
using BG.Feature.NewsAndInsights.Services;
using NSubstitute;
using Sitecore.ContentSearch;
using System.Collections.Generic;
using System.Linq;

namespace BG.Feature.NewsAndInsights.Tests.SearchBase
{
    public class TestableRssNewsFeedService : RssNewsFeedService
    {
        private IEnumerable<NewsSearchResultItem> Items { get; }
        public TestableRssNewsFeedService(INewsRepository newsRepository, IEnumerable<NewsSearchResultItem> items)
        : base(newsRepository)
        {
            Items = items;
        }

        protected override IProviderSearchContext GetSearchContext(SitecoreIndexableItem item)
        {
            var queryable = new SearchProviderQueryable<NewsSearchResultItem>(Items.AsQueryable());

            var searchContext = Substitute.For<IProviderSearchContext>();
            searchContext.GetQueryable<NewsSearchResultItem>().ReturnsForAnyArgs(queryable);

            return searchContext;
        }
    }
}
