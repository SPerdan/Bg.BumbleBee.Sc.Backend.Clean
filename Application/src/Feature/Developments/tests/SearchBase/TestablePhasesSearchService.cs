using BG.Feature.Developments.Models.PhasesSearch;
using BG.Feature.Developments.Services;
using NSubstitute;
using Sitecore.ContentSearch;
using System.Collections.Generic;
using System.Linq;

namespace BG.Feature.Developments.Tests.SearchBase
{
    public class TestablePhasesSearchService : PhasesSearchService
    {
        private IEnumerable<PhasesSearchResultItem> Items { get; }

        public TestablePhasesSearchService(IEnumerable<PhasesSearchResultItem> items)
        {
            Items = items;
        }

        protected override IProviderSearchContext GetSearchContext(SitecoreIndexableItem item)
        {
            var queryable = new SearchProviderQueryable<PhasesSearchResultItem>(Items.AsQueryable());

            var searchContext = Substitute.For<IProviderSearchContext>();
            searchContext.GetQueryable<PhasesSearchResultItem>().ReturnsForAnyArgs(queryable);

            return searchContext;
        }
    }
}