using BG.Feature.Developments.Models.CollectionMapsSearch;
using BG.Feature.Developments.Services;
using NSubstitute;
using Sitecore.ContentSearch;
using System.Collections.Generic;
using System.Linq;

namespace BG.Feature.Developments.Tests.SearchBase
{
    public class TestableCollectionMapsSearchService : CollectionMapsSearchService
    {
        private IEnumerable<CollectionMapsSearchResultItem> Items { get; }

        public TestableCollectionMapsSearchService(IEnumerable<CollectionMapsSearchResultItem> items)
        {
            Items = items;
        }

        protected override IProviderSearchContext GetSearchContext(SitecoreIndexableItem item)
        {
            var queryable = new SearchProviderQueryable<CollectionMapsSearchResultItem>(Items.AsQueryable());

            var searchContext = Substitute.For<IProviderSearchContext>();
            searchContext.GetQueryable<CollectionMapsSearchResultItem>().ReturnsForAnyArgs(queryable);

            return searchContext;
        }
    }
}
