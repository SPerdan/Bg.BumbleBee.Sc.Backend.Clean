using BG.Feature.MyHomePlus.Models.DevelopmentsSearch;
using BG.Feature.MyHomePlus.Services;
using NSubstitute;
using Sitecore.ContentSearch;
using System.Collections.Generic;
using System.Linq;

namespace BG.Feature.MyHomePlus.Tests.SearchBase
{
    public class TestableMhpDevelopmentsSearchService : MhpDevelopmentsSearchService
    {
        private IEnumerable<DevelopmentsSearchResultItem> Items { get; }

        public TestableMhpDevelopmentsSearchService(IEnumerable<DevelopmentsSearchResultItem> items)
        {
            Items = items;
        }

        protected override IProviderSearchContext GetSearchContext(SitecoreIndexableItem item)
        {
            var queryable = new SearchProviderQueryable<DevelopmentsSearchResultItem>(Items.AsQueryable());

            var searchContext = Substitute.For<IProviderSearchContext>();
            searchContext.GetQueryable<DevelopmentsSearchResultItem>().ReturnsForAnyArgs(queryable);

            return searchContext;
        }
    }
}
