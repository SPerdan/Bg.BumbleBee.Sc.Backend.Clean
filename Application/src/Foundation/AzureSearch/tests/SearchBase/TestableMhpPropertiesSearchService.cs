using BG.Foundation.AzureSearch.Models.PropertiesSearch;
using BG.Foundation.AzureSearch.Services.Mhp;
using NSubstitute;
using Sitecore.ContentSearch;
using System.Collections.Generic;
using System.Linq;

namespace BG.Foundation.AzureSearch.Tests.SearchBase
{
    public class TestableMhpPropertiesSearchService : MhpPropertiesSearchService
    {
        private IEnumerable<PropertySearchResultItem> Items { get; }
        public TestableMhpPropertiesSearchService(IEnumerable<PropertySearchResultItem> items)
        {
            Items = items;
        }

        protected override IProviderSearchContext GetSearchContext(SitecoreIndexableItem item)
        {
            var queryable = new SearchProviderQueryable<PropertySearchResultItem>(Items.AsQueryable());

            var searchContext = Substitute.For<IProviderSearchContext>();
            searchContext.GetQueryable<PropertySearchResultItem>().ReturnsForAnyArgs(queryable);

            return searchContext;
        }
    }
}
