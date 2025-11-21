using BG.Feature.Developments.Models.DevelopmentsSearchPage;
using BG.Feature.Developments.Repositories;
using BG.Feature.Developments.Services;
using NSubstitute;
using Sitecore.ContentSearch;
using System.Collections.Generic;
using System.Linq;

namespace BG.Feature.Developments.Tests.SearchBase
{
    public class TestableDevelopmentsSearchPageService : DevelopmentsSearchPageService
    {
        private IEnumerable<DevelopmentSearchPageResultItem> Items { get; }

        public TestableDevelopmentsSearchPageService(IDevelopmentsRepository developmentsRepository, IPropertiesSearchService propertiesSearchService, IEnumerable<DevelopmentSearchPageResultItem> items)
            : base(developmentsRepository, propertiesSearchService)
        {
            Items = items;
        }

        protected override IProviderSearchContext GetSearchContext(SitecoreIndexableItem item)
        {
            var queryable = new SearchProviderQueryable<DevelopmentSearchPageResultItem>(Items.AsQueryable());

            var searchContext = Substitute.For<IProviderSearchContext>();
            searchContext.GetQueryable<DevelopmentSearchPageResultItem>().ReturnsForAnyArgs(queryable);

            return searchContext;
        }
    }
}
