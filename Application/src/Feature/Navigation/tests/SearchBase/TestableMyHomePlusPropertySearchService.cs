using BG.Feature.Navigation.Models.MhpPropertiesSearch;
using BG.Feature.Navigation.Services;
using NSubstitute;
using Sitecore.ContentSearch;
using System.Collections.Generic;
using System.Linq;

namespace BG.Feature.Navigation.Tests.SearchBase
{
    public class TestableMyHomePlusPropertySearchService : MyHomePlusPropertySearchService
    {
        private IEnumerable<MhpPropertySearchResultItem> Items { get; }

        public TestableMyHomePlusPropertySearchService(IEnumerable<MhpPropertySearchResultItem> items)
        {
            Items = items;
        }

        protected override IProviderSearchContext GetSearchContext(SitecoreIndexableItem item)
        {
            var queryable = new SearchProviderQueryable<MhpPropertySearchResultItem>(Items.AsQueryable());

            var searchContext = Substitute.For<IProviderSearchContext>();
            searchContext.GetQueryable<MhpPropertySearchResultItem>().ReturnsForAnyArgs(queryable);

            return searchContext;
        }
    }
}
