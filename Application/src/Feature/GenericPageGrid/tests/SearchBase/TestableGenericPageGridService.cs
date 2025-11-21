using BG.Feature.GenericPageGrid.Model;
using BG.Feature.GenericPageGrid.Repositories;
using BG.Feature.GenericPageGrid.Services;
using NSubstitute;
using Sitecore.ContentSearch;
using System.Collections.Generic;
using System.Linq;

namespace BG.Feature.GenericPageGrid.Tests.SearchBase
{
    public class TestableGenericPageGridService : GenericPageGridService
    {
        private IEnumerable<GenericGridPageSearchResultItem> Items { get; }
        public TestableGenericPageGridService(IGenericPageGridRepository genericPageGridRepository, IEnumerable<GenericGridPageSearchResultItem> items)
            : base(genericPageGridRepository)
        {
            Items = items;
        }

        protected override IProviderSearchContext GetSearchContext(SitecoreIndexableItem item)
        {
            var queryable = new SearchProviderQueryable<GenericGridPageSearchResultItem>(Items.AsQueryable());

            var searchContext = Substitute.For<IProviderSearchContext>();
            searchContext.GetQueryable<GenericGridPageSearchResultItem>().ReturnsForAnyArgs(queryable);

            return searchContext;
        }
    }
}
