using BG.Feature.Developments.Models.DevelopmentsSearch;
using BG.Feature.Developments.Services;
using NSubstitute;
using Sitecore.ContentSearch;
using System.Collections.Generic;
using System.Linq;

namespace BG.Feature.Developments.Tests.SearchBase
{
    public class TestableCommercialUnitsSearchService : CommercialUnitsSearchService
    {
        private IEnumerable<CommercialUnitsSearchResultItem> Items { get; }

        public TestableCommercialUnitsSearchService(IEnumerable<CommercialUnitsSearchResultItem> items)
        {
            Items = items;
        }

        protected override IProviderSearchContext GetSearchContext(SitecoreIndexableItem item)
        {
            var queryable = new SearchProviderQueryable<CommercialUnitsSearchResultItem>(Items.AsQueryable());

            var searchContext = Substitute.For<IProviderSearchContext>();
            searchContext.GetQueryable<CommercialUnitsSearchResultItem>().ReturnsForAnyArgs(queryable);

            return searchContext;
        }
    }
}
