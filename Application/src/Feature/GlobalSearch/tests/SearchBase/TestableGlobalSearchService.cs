using BG.Feature.GlobalSearch.Models;
using BG.Feature.GlobalSearch.Services;
using BG.Foundation.Dictionary.Helpers;
using NSubstitute;
using Sitecore.ContentSearch;
using System.Collections.Generic;
using System.Linq;

namespace BG.Feature.GlobalSearch.Tests.SearchBase
{
    public class TestableGlobalSearchService : GlobalSearchService
    {
        private IEnumerable<GlobalSearchResultItem> Items { get; }

        public TestableGlobalSearchService(IDictionaryExtensions dictionaryExtensions, IEnumerable<GlobalSearchResultItem> items)
            : base(dictionaryExtensions)
        {
            Items = items;
        }

        protected override IProviderSearchContext GetSearchContext(SitecoreIndexableItem item)
        {
            var queryable = new SearchProviderQueryable<GlobalSearchResultItem>(Items.AsQueryable());

            var searchContext = Substitute.For<IProviderSearchContext>();
            searchContext.GetQueryable<GlobalSearchResultItem>().ReturnsForAnyArgs(queryable);

            return searchContext;
        }
    }
}
