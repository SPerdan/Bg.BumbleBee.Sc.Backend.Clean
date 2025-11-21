using BG.Feature.Developments.Models.PropertiesSearch;
using BG.Feature.Developments.Services;
using NSubstitute;
using Sitecore.ContentSearch;
using System.Collections.Generic;
using System.Linq;

namespace BG.Feature.Developments.Tests.SearchBase
{
    public class TestablePropertiesSearchService : PropertiesSearchService
    {
        private IEnumerable<PropertiesSearchResultItem> Items { get; }

        public TestablePropertiesSearchService(IEnumerable<PropertiesSearchResultItem> items)
        {
            Items = items;
        }

        protected override IProviderSearchContext GetSearchContext(SitecoreIndexableItem item)
        {
            var queryable = new SearchProviderQueryable<PropertiesSearchResultItem>(Items.AsQueryable());

            var searchContext = Substitute.For<IProviderSearchContext>();
            searchContext.GetQueryable<PropertiesSearchResultItem>().ReturnsForAnyArgs(queryable);

            return searchContext;
        }
    }
}
