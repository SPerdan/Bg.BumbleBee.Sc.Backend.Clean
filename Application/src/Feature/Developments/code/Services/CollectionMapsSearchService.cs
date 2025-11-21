using BG.Feature.Developments.Models;
using BG.Feature.Developments.Models.CollectionMapsSearch;
using BG.Foundation.AzureSearch.Models.AzureSearch;
using BG.Foundation.AzureSearch.Services.AzureSearch;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using Sitecore.Common;
using Sitecore.ContentSearch;
using Sitecore.ContentSearch.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace BG.Feature.Developments.Services
{
    public class CollectionMapsSearchService : ICollectionMapsSearchService
    {
        private SearchService<CollectionMapsSearchResultItem> SearchService { get; }
        private SearchIndexResolver SearchIndexResolver { get; }
        public CollectionMapsSearchService()
        {
            SearchIndexResolver = DependencyResolver.Current.GetService<SearchIndexResolver>();
            SearchService = new SearchService<CollectionMapsSearchResultItem>(GetSettings());
        }
        public IEnumerable<CollectionMapItem> SearchCollectionMapsService(ICollectionMapsQuery query)
        {
            int count = 0;
            return SearchCollectionMapsService(query, out count);
        }

        public IEnumerable<CollectionMapItem> SearchCollectionMapsService(ICollectionMapsQuery query, out int count)
        {
            count = 0;
            using (var context = GetSearchContext(SearchService.ContextItem))
            {
                var queryable = CreateAndInitializeQuery(context);

                queryable = FilterCollectionMapsOnCollectionIds(queryable, query);

                var results = queryable.GetResults();
                count = results.TotalSearchResults;

                if (results.Hits.Any())
                {
                    return results.Hits
                         .Select(i => new CollectionMapItem
                         {
                             PropertyId = i.Document.PropertyId,
                             CollectionId = i.Document.CollectionId,
                             CollectionPropertyMapID = i.Document.CollectionPropertyMapID
                         });
                }
            }

            return new List<CollectionMapItem>();
        }

        private static SearchSettingsBase GetSettings()
        {
            return new SearchSettingsBase
            {
                Root = ItemExtensions.GetItemByPath(Sitecore.Configuration.Settings.GetSetting(Constants.DynamicsData.CollectionMapsFolder), false),
                Templates = new[] { Templates.DynamicsData.CollectionMap.ID }
            };
        }

        protected virtual IProviderSearchContext GetSearchContext(SitecoreIndexableItem item)
        {
            return SearchIndexResolver.GetIndex(item).CreateSearchContext();
        }

        private IQueryable<CollectionMapsSearchResultItem> CreateAndInitializeQuery(IProviderSearchContext context)
        {
            return SearchService.CreateAndInitializeQuery(context);
        }
        private static IQueryable<CollectionMapsSearchResultItem> FilterCollectionMapsOnItemId(IQueryable<CollectionMapsSearchResultItem> queryable, ICollectionMapsQuery query)
        {
            return query.ItemId.IsNull ? queryable : queryable.Where(i => query.ItemId == i.PageId);
        }

        private static IQueryable<CollectionMapsSearchResultItem> FilterCollectionMapsOnCollectionIds(IQueryable<CollectionMapsSearchResultItem> queryable, ICollectionMapsQuery query)
        {
            return !string.IsNullOrEmpty(query.CollectionId) ? queryable.Where(i => query.CollectionId == i.CollectionId) : queryable;
        }
    }
}