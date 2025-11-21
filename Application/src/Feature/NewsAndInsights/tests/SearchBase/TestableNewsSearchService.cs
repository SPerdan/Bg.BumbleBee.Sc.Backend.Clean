using BG.Feature.NewsAndInsights.Models;
using BG.Feature.NewsAndInsights.Repositories;
using BG.Feature.NewsAndInsights.Services;
using BG.Foundation.Dictionary.Helpers;
using NSubstitute;
using Sitecore.ContentSearch;
using System.Collections.Generic;
using System.Linq;

namespace BG.Feature.NewsAndInsights.Tests.SearchBase
{
    public class TestableNewsSearchService : NewsSearchService
    {
        private IEnumerable<NewsSearchResultItem> Items { get; }

        public TestableNewsSearchService(INewsRepository newsRepository, IDictionaryExtensions dictionaryExtensions, IEnumerable<NewsSearchResultItem> items, IInspirationRepository inspirationRepository, IBlogRepository blogRepository)
        : base(newsRepository, dictionaryExtensions)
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
