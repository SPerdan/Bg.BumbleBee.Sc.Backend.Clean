using BG.Feature.Awards.Models;
using BG.Feature.Awards.Repositories;
using BG.Foundation.AzureSearch.Models.AzureSearch;
using BG.Foundation.AzureSearch.Services.AzureSearch;
using Sitecore.ContentSearch;
using Sitecore.ContentSearch.Linq;
using System;
using System.Linq;
using System.Web.Mvc;

namespace BG.Feature.Awards.Services
{
    public class AwardsSearchService : IAwardsSearchService
    {
        private readonly IAwardsRepository _awardsRepository;

        private SearchIndexResolver SearchIndexResolver { get; }

        private SearchService<AwardsSearchResultItem> SearchService { get; }

        public AwardsSearchService(IAwardsRepository awardsRepository)
        {
            _awardsRepository = awardsRepository;
            SearchIndexResolver = DependencyResolver.Current.GetService<SearchIndexResolver>();

            SearchService = new SearchService<AwardsSearchResultItem>(GetSettings());
        }

        public AwardsResults SearchAwards(IAwardsQuery query)
        {
            using (var context = GetSearchContext(SearchService.ContextItem))
            {
                var queryable = CreateAndInitializeQuery(context);

                queryable = FilterAwardsOnYear(queryable, query);

                queryable = queryable.OrderByDescending(i => i.AwardDate);

                queryable = SearchService.AddPaging(queryable, query, Constants.SettingsItems.DefaultItemsPerPage);

                var results = queryable.GetResults();

                if (results != null && results.Hits.Any())
                {
                    return PopulateAwardsResults(results);
                }
            }

            return null;
        }

        private AwardsResults PopulateAwardsResults(SearchResults<AwardsSearchResultItem> results)
        {
            return new AwardsResults
            {
                TotalNumberResults = results.TotalSearchResults,
                AwardsItems = results.Hits
                    .Select(i => _awardsRepository.GetAwardItem(i.Document))
                    .Where(i => i != null)
                    .ToList()
            };
        }

        protected virtual IProviderSearchContext GetSearchContext(SitecoreIndexableItem item)
        {
            return SearchIndexResolver.GetIndex(item).CreateSearchContext();
        }

        private IQueryable<AwardsSearchResultItem> CreateAndInitializeQuery(IProviderSearchContext context)
        {
            return SearchService.CreateAndInitializeQuery(context);
        }

        private static IQueryable<AwardsSearchResultItem> FilterAwardsOnYear(IQueryable<AwardsSearchResultItem> queryable, IAwardsQuery query)
        {
            var lowerDate = (query.AwardYear > 0) ? new DateTime(query.AwardYear, 1, 1) : new DateTime();
            var upperDate = (query.AwardYear > 0) ? new DateTime(query.AwardYear + 1, 1, 1) : new DateTime();
            return query.AwardYear == 0 ? queryable : queryable.Where(i => i.AwardDate >= lowerDate && i.AwardDate < upperDate);
        }

        private SearchSettingsBase GetSettings()
        {
            return new SearchSettingsBase
            {
                Root = _awardsRepository.GetAwardsYearsFolder(Sitecore.Configuration.Settings.GetSetting(Constants.SettingsItems.AwardsRootPath)),
                Templates = new[] { Templates.Award.ID }
            };
        }
    }
}