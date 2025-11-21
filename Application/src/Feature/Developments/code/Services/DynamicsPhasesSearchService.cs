using BG.Feature.Developments.Models.DynamicsPhasesSearch;
using BG.Foundation.AzureSearch.Models.AzureSearch;
using BG.Foundation.AzureSearch.Services.AzureSearch;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using Sitecore.ContentSearch;
using Sitecore.ContentSearch.Linq;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace BG.Feature.Developments.Services
{
    public class DynamicsPhasesSearchService : IDynamicsPhasesSearchService
    {
        private SearchService<DynamicsPhasesSearchResultItem> SearchService { get; }

        private SearchIndexResolver SearchIndexResolver { get; }

        public DynamicsPhasesSearchService()
        {
            SearchIndexResolver = DependencyResolver.Current.GetService<SearchIndexResolver>();
            SearchService = new SearchService<DynamicsPhasesSearchResultItem>(GetSettings());
        }

        public DynamicsPhaseItem SearchDynamicsPhase(IDynamicsPhasesQuery query)
        {
            using (var context = GetSearchContext(SearchService.ContextItem))
            {
                var queryable = CreateAndInitializeQuery(context);

                queryable = FilterDynamicsPhasesOnPhaseId(queryable, query);

                var results = queryable.GetResults();

                if (results == null || !results.Hits.Any())
                {
                    return null;
                }

                var hit = results.Hits.OrderByDescending(x => x.Document.UpdatedDate).FirstOrDefault();

                return new DynamicsPhaseItem
                {
                    Id = hit?.Document?.PageId,
                    PhaseMarketingName = hit?.Document?.PhaseMarketingName
                };
            }
        }

        public IEnumerable<DynamicsPhaseItem> SearchDynamicsPhases(IDynamicsPhasesQuery query)
        {
            using (var context = GetSearchContext(SearchService.ContextItem))
            {
                var queryable = CreateAndInitializeQuery(context);

                queryable = FilterDynamicsPhasesOnPhaseIds(queryable, query);

                var results = queryable.GetResults();

                if (results != null && results.Hits.Any())
                {
                    return results.Hits
                        .Select(i => new DynamicsPhaseItem
                        {
                            Id = i.Document.PageId,
                            PhaseId = i.Document.PhaseId,
                            DevelopmentId = i.Document.DevelopmentId,
                            PhaseMarketingName = i.Document.PhaseMarketingName
                        });
                }
            }
            return new List<DynamicsPhaseItem>();
        }

        protected virtual IProviderSearchContext GetSearchContext(SitecoreIndexableItem item)
        {
            return SearchIndexResolver.GetIndex(item).CreateSearchContext();
        }

        private IQueryable<DynamicsPhasesSearchResultItem> CreateAndInitializeQuery(IProviderSearchContext context)
        {
            return SearchService.CreateAndInitializeQuery(context);
        }

        private static IQueryable<DynamicsPhasesSearchResultItem> FilterDynamicsPhasesOnPhaseId(IQueryable<DynamicsPhasesSearchResultItem> queryable, IDynamicsPhasesQuery query)
        {
            return string.IsNullOrWhiteSpace(query.PhaseId) ? queryable : queryable.Where(i => i.PhaseId.Equals(query.PhaseId));
        }

        private static IQueryable<DynamicsPhasesSearchResultItem> FilterDynamicsPhasesOnPhaseIds(IQueryable<DynamicsPhasesSearchResultItem> queryable, IDynamicsPhasesQuery query)
        {
            return query.PhaseIds.Any() ? queryable.Where(i => query.PhaseIds.Contains(i.PhaseId)) : queryable;
        }

        private static SearchSettingsBase GetSettings()
        {
            return new SearchSettingsBase
            {
                Root = ItemExtensions.GetItemByPath(Sitecore.Configuration.Settings.GetSetting(Constants.DynamicsData.PhasesFolder), false),
                Templates = new[] { Templates.DynamicsData.Phase.ID }
            };
        }
    }
}