using BG.Feature.Awards.Models;
using BG.Feature.Awards.Repositories;
using BG.Feature.Awards.Services;
using NSubstitute;
using Sitecore.ContentSearch;
using System.Collections.Generic;
using System.Linq;

namespace BG.Feature.Awards.Tests.SearchBase
{
    public class TestableAwardsSearchService : AwardsSearchService
    {
        private IEnumerable<AwardsSearchResultItem> Items { get; }
        public TestableAwardsSearchService(IAwardsRepository awardsRepository, IEnumerable<AwardsSearchResultItem> items)
            : base(awardsRepository)
        {
            Items = items;
        }

        protected override IProviderSearchContext GetSearchContext(SitecoreIndexableItem item)
        {
            var queryable = new SearchProviderQueryable<AwardsSearchResultItem>(Items.AsQueryable());

            var searchContext = Substitute.For<IProviderSearchContext>();
            searchContext.GetQueryable<AwardsSearchResultItem>().ReturnsForAnyArgs(queryable);

            return searchContext;
        }
    }
}
