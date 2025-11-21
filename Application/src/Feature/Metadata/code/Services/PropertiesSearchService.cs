using BG.Foundation.AzureSearch.Services.AzureSearch;
using System.Web.Mvc;
using Sitecore.ContentSearch;
using Sitecore.ContentSearch.Linq;
using BG.Feature.Metadata.Models.PropertiesSearch;
using System.Linq;
using BG.Foundation.AzureSearch.Models.AzureSearch;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Feature.Developments.Metadata.PropertiesSearch;

namespace BG.Feature.Metadata.Services
{
    public class PropertiesSearchService : IPropertiesSearchService
    {
        private SearchService<PropertiesSearchResultItem> SearchService { get; }
        private SearchIndexResolver SearchIndexResolver { get; }

        public PropertiesSearchService()
        {
            SearchIndexResolver = DependencyResolver.Current.GetService<SearchIndexResolver>();
            SearchService = new SearchService<PropertiesSearchResultItem>(GetSettings());
        }

        public PropertyItem GetPropertyById(IPropertiesQuery query)
        {
            using (var context = GetSearchContext(SearchService.ContextItem))
            {
                var queryable = CreateAndInitializeQuery(context);
                queryable = FilterPropertiesOnItemId(queryable, query);
                var results = queryable.GetResults();
                if (results.Hits.Any())
                {
                    return results.Hits
                        .Select(i => new PropertyItem
                        {
                            PropertyNumber = i.Document.PropertyNumber,
                            PhaseId = i.Document.PhaseId
                        }).FirstOrDefault();
                }
            }
            return null;
        }

        protected virtual IProviderSearchContext GetSearchContext(SitecoreIndexableItem item)
        {
            return SearchIndexResolver.GetIndex(item).CreateSearchContext();
        }

        private IQueryable<PropertiesSearchResultItem> CreateAndInitializeQuery(IProviderSearchContext context)
        {
            return SearchService.CreateAndInitializeQuery(context);
        }

        private static IQueryable<PropertiesSearchResultItem> FilterPropertiesOnItemId(IQueryable<PropertiesSearchResultItem> queryable, IPropertiesQuery query)
        {
            return query.ItemId.IsNull ? queryable : queryable.Where(i => query.ItemId == i.PageId);
        }

        private static SearchSettingsBase GetSettings()
        {
            return new SearchSettingsBase
            {
                Root = ItemExtensions.GetItemByPath(Sitecore.Configuration.Settings.GetSetting(Constants.DynamicsData.PropertiesFolder), false),
                Templates = new[] { Templates.DynamicsData.Property.ID }
            };
        }
    }
}