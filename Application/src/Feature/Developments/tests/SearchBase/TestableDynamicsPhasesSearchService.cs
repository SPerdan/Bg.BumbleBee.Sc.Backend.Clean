using BG.Feature.Developments.Models.DynamicsPhasesSearch;
using BG.Feature.Developments.Services;
using NSubstitute;
using Sitecore.ContentSearch;
using System.Collections.Generic;
using System.Linq;

namespace BG.Feature.Developments.Tests.SearchBase
{
    public class TestableDynamicsPhasesSearchService : DynamicsPhasesSearchService
    {
        private IEnumerable<DynamicsPhasesSearchResultItem> Items { get; }

        public TestableDynamicsPhasesSearchService(IEnumerable<DynamicsPhasesSearchResultItem> items)
        {
            Items = items;
        }

        protected override IProviderSearchContext GetSearchContext(SitecoreIndexableItem item)
        {
            var queryable = new SearchProviderQueryable<DynamicsPhasesSearchResultItem>(Items.AsQueryable());

            var searchContext = Substitute.For<IProviderSearchContext>();
            searchContext.GetQueryable<DynamicsPhasesSearchResultItem>().ReturnsForAnyArgs(queryable);

            return searchContext;
        }
    }
}
