using BG.Feature.Developments.Models.PhasesSearch;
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
    public class PhasesSearchService : IPhasesSearchService
    {
        private SearchService<PhasesSearchResultItem> SearchService { get; }

        private SearchIndexResolver SearchIndexResolver { get; }

        public PhasesSearchService()
        {
            SearchIndexResolver = DependencyResolver.Current.GetService<SearchIndexResolver>();
            SearchService = new SearchService<PhasesSearchResultItem>(GetSettings());
        }

        public IEnumerable<PhaseItem> SearchPhases(IPhasesQuery query)
        {
            using (var context = GetSearchContext(SearchService.ContextItem))
            {
                var queryable = CreateAndInitializeQuery(context);

                queryable = FilterPhaseOnDynamicsIds(queryable, query);
                queryable = FilterPhaseOnIsAvailable(queryable);
                queryable = OrderPhasesByName(queryable);

                var results = queryable.GetResults();

                if (results != null && results.Hits.Any())
                {
                    return results.Hits
                        .Select(i => new PhaseItem()
                        {
                            PhaseId = i.Document.PageId,
                            PhaseName = i.Document.PageTitle,
                            PhaseDevelopmentName = i.Document.PhaseDevelopmentName,
                            PhaseAddress = i.Document.PhaseAddress,
                            PhaseStatus = i.Document.PhaseStatus,
                            PhaseUrl = i.Document.PhaseUrl?.Replace(" ", "-"),
                            PhasePhoneNumber = i.Document.PhasePhoneNumber,
                            DynamicsPhaseId = i.Document.DynamicsPhaseId
                        });
                }
            }

            return new List<PhaseItem>();
        }

        private IQueryable<PhasesSearchResultItem> CreateAndInitializeQuery(IProviderSearchContext context)
        {
            return SearchService.CreateAndInitializeQuery(context);
        }

        private static IQueryable<PhasesSearchResultItem> FilterPhaseOnDynamicsIds(IQueryable<PhasesSearchResultItem> queryable, IPhasesQuery query)
        {
            return query.DynamicsPhaseIds.Any() ? queryable.Where(i => query.DynamicsPhaseIds.Contains(i.DynamicsPhaseId)) : queryable;
        }

        private static IQueryable<PhasesSearchResultItem> FilterPhaseOnIsAvailable(IQueryable<PhasesSearchResultItem> queryable)
        {
            return queryable.Where(i => i.IsAvailable);
        }

        private static IQueryable<PhasesSearchResultItem> OrderPhasesByName(IQueryable<PhasesSearchResultItem> queryable)
        {
            return queryable.OrderBy(i => i.Name);
        }

        protected virtual IProviderSearchContext GetSearchContext(SitecoreIndexableItem item)
        {
            return SearchIndexResolver.GetIndex(item).CreateSearchContext();
        }

        private static SearchSettingsBase GetSettings()
        {
            return new SearchSettingsBase
            {
                Root = ItemExtensions.GetItemByPath(Sitecore.Configuration.Settings.GetSetting(Constants.SettingsItems.DevelopmentsRootPath)),
                Templates = new[] { Templates.Pages.PhasePage.ID }
            };
        }
    }
}