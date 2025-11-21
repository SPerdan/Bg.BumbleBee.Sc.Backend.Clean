using BG.Foundation.BumbleBeeScSettings.Extensions;
using Sitecore.ContentSearch;
using Sitecore.ContentSearch.Linq;
using System.Linq;
using System.Web.Mvc;
using BG.Foundation.AzureSearch.Models.DynamicsSearch.Phase;
using BG.Foundation.AzureSearch.Services.AzureSearch;
using BG.Foundation.AzureSearch.Models.AzureSearch;
using Sitecore.Data.Items;
using System.Collections.Generic;
using Sitecore.Data;

namespace BG.Foundation.AzureSearch.Services.DynamicsSearch.Phase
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

        public Item GetRelatedPhasePage(string dynamicsPhaseId)
        {
            if (string.IsNullOrWhiteSpace(dynamicsPhaseId))
            {
                return null;
            }

            var dynamicsPhase = GetDynamicsPhaseItem(dynamicsPhaseId);

            return dynamicsPhase != null ? GetRelatedPageForItem(Sitecore.Context.Database.GetItem(dynamicsPhase.Id), Templates.PhasePage.ID) : null;
        }

        private DynamicsPhaseItem GetDynamicsPhaseItem(string dynamicsPhaseId)
        {
            return SearchDynamicsPhase(BuildDynamicsPhasesQuery(dynamicsPhaseId));
        }

        private Item GetRelatedPageForItem(Item item, ID relatedItemTemplate)
        {
            var linkedItems = GetItemReferralItems(item).ToList();

            return linkedItems.Any() ? linkedItems.FirstOrDefault(i => i.TemplateID == relatedItemTemplate) : null;
        }

        private IEnumerable<Item> GetItemReferralItems(Item item)
        {
            if (item == null)
            {
                return new List<Item>();
            }

            // Get all items referring to the item
            var links = Sitecore.Globals.LinkDatabase.GetReferrers(item);

            // and filter the referrers - we don't need to include masters
            var result = links?.Where(link => link.SourceDatabaseName == Sitecore.Context.Database.Name)
                .Select(link => Sitecore.Context.Database.Items[link.SourceItemID])
                .Where(i => i != null && item.Name != BumbleBeeScSettings.Constants.SitecoreTerms.StandardValue);

            return result;
        }

        private IDynamicsPhasesQuery BuildDynamicsPhasesQuery(string fieldValue)
        {
            var query = new DynamicsPhasesQuery()
            {
                PhaseId = fieldValue
            };

            return query;
        }

        private DynamicsPhaseItem SearchDynamicsPhase(IDynamicsPhasesQuery query)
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
                return new DynamicsPhaseItem { Id = hit?.Document?.PageId };
            }
        }

        protected virtual IProviderSearchContext GetSearchContext(SitecoreIndexableItem item)
        {
            return SearchIndexResolver.GetIndex(item).CreateSearchContext();
        }

        private IQueryable<DynamicsPhasesSearchResultItem> CreateAndInitializeQuery(IProviderSearchContext context)
        {
            return SearchService.CreateAndInitializeQuery(context);
        }

        private IQueryable<DynamicsPhasesSearchResultItem> FilterDynamicsPhasesOnPhaseId(IQueryable<DynamicsPhasesSearchResultItem> queryable, IDynamicsPhasesQuery query)
        {
            return string.IsNullOrWhiteSpace(query.PhaseId) ? queryable : queryable.Where(i => i.PhaseId.Equals(query.PhaseId));
        }

        private SearchSettingsBase GetSettings()
        {
            return new SearchSettingsBase
            {
                Root = ItemExtensions.GetItemByPath(Sitecore.Configuration.Settings.GetSetting(Constants.DynamicsData.PhasesFolder), false),
                Templates = new[] { Templates.DynamicsData.Phase.ID }
            };
        }
    }
}