using BG.Feature.Developments.Models.DevelopmentsSearch;
using BG.Feature.Developments.Utils;
using BG.Foundation.AzureSearch.Models.AzureSearch;
using BG.Foundation.AzureSearch.Services.AzureSearch;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.Common.Helpers;
using Sitecore.ContentSearch;
using Sitecore.ContentSearch.Linq;
using Sitecore.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace BG.Feature.Developments.Services
{
    public class DevelopmentsSearchService : IDevelopmentsSearchService
    {
        private SearchService<DevelopmentsSearchResultItem> SearchService { get; }        
        private readonly IPropertiesSearchService _propertiesSearchService;

        private SearchIndexResolver SearchIndexResolver { get; }

        public DevelopmentsSearchService(IPropertiesSearchService propertiesSearchService)
        {
            SearchIndexResolver = DependencyResolver.Current.GetService<SearchIndexResolver>();
            SearchService = new SearchService<DevelopmentsSearchResultItem>(GetSettings());
            _propertiesSearchService = propertiesSearchService;
        }

        public IEnumerable<DevelopmentItem> SearchDevelopmentsFiltered(IDevelopmentsQuery query, IDevelopmentsService developmentsService, bool availabilityFilter, bool priceRangeFilter)
        {
            var developments = SearchDevelopments(query);
            var devList = developments.ToList();
            List<DevelopmentItem> devList1 = devList;
            foreach (var development in Enumerable.Reverse(devList1))
            {
                if (SearchDevelopmentsFiltered(development.DevelopmentId, developmentsService, availabilityFilter, priceRangeFilter))
                {
                    devList.Remove(development);
                }
            }
            return devList;
        }

        public bool SearchDevelopmentsFiltered(ID developmentId, IDevelopmentsService developmentsService, bool hasAvailable, bool hasPrice)
        {
            var relatedDynamicsItem = developmentsService.GetRelatedDynamicsItem(developmentId);
            var propertiesQuery = Helper.BuildPropertiesQuery(relatedDynamicsItem);
            propertiesQuery.IsReleaseToInternet = true;
            propertiesQuery.ExcludeNotCompleted = false;
            if (hasAvailable)
            {
                propertiesQuery.PropertyStatus = Constants.DevelopmentsListStatus.Available;
            }
            else if (hasPrice)
            {
                propertiesQuery.PropertyHasPrice = true;
                propertiesQuery.ExcludeReserved = true;
            }
            var searchResults = _propertiesSearchService.SearchProperties(propertiesQuery).ToList();
            if (!searchResults.Any())
            {
                return true;
            }
            return false;
        }

        public IEnumerable<DevelopmentItem> SearchDevelopments(IDevelopmentsQuery query, bool log = false)
        {
            using (var context = GetSearchContext(SearchService.ContextItem))
            {
                var queryable = CreateAndInitializeQuery(context);

                queryable = FilterDevelopmentsOnIds(queryable, query);
                queryable = FilterDevelopmentsOnStatus(queryable, query);
                queryable = FilterDevelopmentsOnCity(queryable, query);
                queryable = FilterDevelopmentsOnCounty(queryable, query);
                queryable = FilterDevelopmentsOnDynamicsIds(queryable, query);
                queryable = FilterDevelopmentsOnCompletedStatus(queryable, query);
                queryable = FilterDevelopmentsOnUpdateDate(queryable, query);
                queryable = FilterDevelopmentsOnHelpToBuy(queryable, query);
                queryable = OrderDevelopmentsByName(queryable);

                var results = queryable.GetResults();

                if (log)
                {
                    DeveloperLogHelper.Log($"SearchDevelopments {context?.Index?.Name}");
                }

                if (results != null && results.Hits.Any())
                {
                    return results.Hits
                        .Select(i => new DevelopmentItem()
                        {
                            DevelopmentId = i.Document.PageId,
                            DevelopmentStatus = i.Document.DevelopmentStatus,
                            DevelopmentCity = i.Document.DevelopmentCityRaw.Replace('-',' '),
                            DevelopmentCounty = i.Document.DevelopmentCounty,
                            DynamicsDevelopmentId = i.Document.DynamicsDevelopmentId,
                            DevelopmentName = i.Document.DevelopmentName,
                            DevelopmentTitle = i.Document.PageTitle,
                            DevelopmentAddress = i.Document.DevelopmentAddress,
                            DevelopmentPhoneNumber = i.Document.DevelopmentPhoneNumber,
                            DevelopmentUrl = i.Document.DevelopmentUrl?.Replace(" ","-"),
                            UpdateDate = i.Document.UpdateDate,
                            HelpToBuy = i.Document.HelpToBuy
                        });
                }
            }

            return new List<DevelopmentItem>();
        }

        public DevelopmentItem SearchDevelopment(IDevelopmentsQuery query)
        {
            using (var context = GetSearchContext(SearchService.ContextItem))
            {
                var queryable = CreateAndInitializeQuery(context);

                queryable = FilterDevelopmentsOnId(queryable, query);

                var results = queryable.GetResults();

                if (results == null || !results.Hits.Any())
                {
                    return null;
                }

                var hit = results.Hits.FirstOrDefault();
                if (hit == null)
                {
                    return new DevelopmentItem();
                }

                return new DevelopmentItem
                {
                    DevelopmentId = hit.Document.PageId,
                    DevelopmentStatus = hit.Document.DevelopmentStatus,
                    DevelopmentName = hit.Document.DevelopmentName,
                    DevelopmentAddress = hit.Document.DevelopmentAddress,
                    DevelopmentPhoneNumber = hit.Document.DevelopmentPhoneNumber,
                    DevelopmentUrl = hit.Document.DevelopmentUrl,
                    DynamicsDevelopmentId = hit.Document.DynamicsDevelopmentId
                };
            }
        }

        private IQueryable<DevelopmentsSearchResultItem> CreateAndInitializeQuery(IProviderSearchContext context)
        {
            return SearchService.CreateAndInitializeQuery(context);
        }

        private static IQueryable<DevelopmentsSearchResultItem> FilterDevelopmentsOnStatus(IQueryable<DevelopmentsSearchResultItem> queryable, IDevelopmentsQuery query)
        {
            return query.DevelopmentStatuses.Any() ? queryable.Where(i => query.DevelopmentStatuses.Contains(i.DevelopmentStatus)) : queryable;
        }

        private static IQueryable<DevelopmentsSearchResultItem> FilterDevelopmentsOnCity(IQueryable<DevelopmentsSearchResultItem> queryable, IDevelopmentsQuery query)
        {
            return !string.IsNullOrWhiteSpace(query.DevelopmentCities) ? queryable.Where(i => query.DevelopmentCities.Equals(i.DevelopmentCity)) : queryable;
        }

        private static IQueryable<DevelopmentsSearchResultItem> FilterDevelopmentsOnCounty(IQueryable<DevelopmentsSearchResultItem> queryable, IDevelopmentsQuery query)
        {
            return !string.IsNullOrWhiteSpace(query.DevelopmentCounties) ? queryable.Where(i => query.DevelopmentCounties.Equals(i.DevelopmentCounty)) : queryable;
        }

        private static IQueryable<DevelopmentsSearchResultItem> FilterDevelopmentsOnDynamicsIds(IQueryable<DevelopmentsSearchResultItem> queryable, IDevelopmentsQuery query)
        {
            return query.DynamicsDevelopmentIds.Any() ? queryable.Where(i => query.DynamicsDevelopmentIds.Contains(i.DynamicsDevelopmentId)) : queryable;
        }

        private static IQueryable<DevelopmentsSearchResultItem> OrderDevelopmentsByName(IQueryable<DevelopmentsSearchResultItem> queryable)
        {
            return queryable.OrderBy(i => i.Name);
        }

        private static IQueryable<DevelopmentsSearchResultItem> FilterDevelopmentsOnId(IQueryable<DevelopmentsSearchResultItem> queryable, IDevelopmentsQuery query)
        {
            return ID.IsNullOrEmpty(query.DevelopmentId) ? queryable : queryable.Where(i => query.DevelopmentId == i.PageId);
        }

        private static IQueryable<DevelopmentsSearchResultItem> FilterDevelopmentsOnIds(IQueryable<DevelopmentsSearchResultItem> queryable, IDevelopmentsQuery query)
        {
            return query.DevelopmentIds.Any() ? queryable.Where(i => query.DevelopmentIds.Contains(i.PageId)) : queryable;
        }

        private static IQueryable<DevelopmentsSearchResultItem> FilterDevelopmentsOnUpdateDate(IQueryable<DevelopmentsSearchResultItem> queryable, IDevelopmentsQuery query)
        {
            return query.UpdateDate.HasValue
                ? queryable.Where(i => i.UpdateDate > query.UpdateDate.Value)
                : queryable;
        }
        private static IQueryable<DevelopmentsSearchResultItem> FilterDevelopmentsOnHelpToBuy(IQueryable<DevelopmentsSearchResultItem> queryable, IDevelopmentsQuery query)
        {
            return !query.HelpToBuy
                ? queryable
                : queryable.Where(i => query.HelpToBuy==i.HelpToBuy);
        }
        protected virtual IProviderSearchContext GetSearchContext(SitecoreIndexableItem item)
        {
            return SearchIndexResolver.GetIndex(item).CreateSearchContext();
        }

        private static IQueryable<DevelopmentsSearchResultItem> FilterDevelopmentsOnCompletedStatus(IQueryable<DevelopmentsSearchResultItem> queryable, IDevelopmentsQuery query)
        {
            if (query.ExcludeCompleted.HasValue && query.ExcludeCompleted.Value)
            {
                return queryable.Where(x => x.DevelopmentStatus != Constants.DevelopmentsListStatus.Completed);
            }
            return queryable;
        }

        private static SearchSettingsBase GetSettings()
        {
            return new SearchSettingsBase
            {
                Root = ItemExtensions.GetItemByPath(Sitecore.Configuration.Settings.GetSetting(Constants.SettingsItems.DevelopmentsRootPath)),
                Templates = new[] { Templates.Pages.DevelopmentPage.ID }
            };
        }
    }
}