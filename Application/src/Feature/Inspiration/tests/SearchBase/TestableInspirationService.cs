using BG.Feature.Inspiration.Models;
using BG.Feature.Inspiration.Repositories;
using BG.Feature.Inspiration.Services;
using NSubstitute;
using Sitecore.ContentSearch;
using System.Collections.Generic;
using System.Linq;

namespace BG.Feature.Inspiration.Tests.SearchBase
{
    public class TestableInspirationService : InspirationService
    {
        private IEnumerable<InspirationSearchResultItem> Items { get; }

        public TestableInspirationService(IInspirationRepository inspirationRepository, IEnumerable<InspirationSearchResultItem> items) : base(inspirationRepository)
        {
            Items = items;
        }

        protected override IProviderSearchContext GetSearchContext(SitecoreIndexableItem item)
        {
            var queryable = new SearchProviderQueryable<InspirationSearchResultItem>(Items.AsQueryable());
            var searchContext = Substitute.For<IProviderSearchContext>();

            searchContext.GetQueryable<InspirationSearchResultItem>().ReturnsForAnyArgs(queryable);

            return searchContext;
        }
    }
}