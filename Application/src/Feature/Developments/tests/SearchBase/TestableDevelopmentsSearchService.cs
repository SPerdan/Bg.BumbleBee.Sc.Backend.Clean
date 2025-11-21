using BG.Feature.Developments.Models.DevelopmentsSearch;
using BG.Feature.Developments.Services;
using NSubstitute;
using Sitecore.ContentSearch;
using System.Collections.Generic;
using System.Linq;

namespace BG.Feature.Developments.Tests.SearchBase
{
    public class TestableDevelopmentsSearchService : DevelopmentsSearchService
    {
        private IEnumerable<DevelopmentsSearchResultItem> Items { get; }

        public TestableDevelopmentsSearchService(IEnumerable<DevelopmentsSearchResultItem> items) : base (null)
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
