using BG.Feature.MyHomePlus.Models.DevelopmentsSearch;
using BG.Foundation.AzureSearch.Models.AzureSearch;
using BG.Foundation.AzureSearch.Services.AzureSearch;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using Sitecore.ContentSearch;
using Sitecore.ContentSearch.Linq;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace BG.Feature.MyHomePlus.Services
{
    public class MhpDevelopmentsSearchService : IMhpDevelopmentsSearchService
    {
        private SearchService<DevelopmentsSearchResultItem> SearchService { get; }
        private SearchIndexResolver SearchIndexResolver { get; }

        public MhpDevelopmentsSearchService()
        {
            SearchIndexResolver = DependencyResolver.Current.GetService<SearchIndexResolver>();
            SearchService = new SearchService<DevelopmentsSearchResultItem>(GetSettings());
        }

        public IEnumerable<DevelopmentsSearchResultItem> SearchDevelopments(IDevelopmentsSearchQuery query)
        {
            using (var context = GetSearchContext(SearchService.ContextItem))
            {
                var queryable = CreateAndInitializeQuery(context);
                queryable = FilterDevelopmentsOnDynamicsIds(queryable, query);
                queryable = queryable.OrderBy(i => i.Name);

                var results = queryable.GetResults();

                if (results != null && results.Hits.Any())
                {
                    return results.Hits.Select(result => result.Document).ToList();
                }

                return new List<DevelopmentsSearchResultItem>();
            }
        }

        private static IQueryable<DevelopmentsSearchResultItem> FilterDevelopmentsOnDynamicsIds(IQueryable<DevelopmentsSearchResultItem> queryable, IDevelopmentsSearchQuery query)
        {
            return query.DevelopmentsIds.Any() ? queryable.Where(i => query.DevelopmentsIds.Contains(i.DynamicsDevelopmentId)) : queryable;
        }

        protected virtual IProviderSearchContext GetSearchContext(SitecoreIndexableItem item)
        {
            return SearchIndexResolver.GetIndex(item).CreateSearchContext();
        }

        private IQueryable<DevelopmentsSearchResultItem> CreateAndInitializeQuery(IProviderSearchContext context)
        {
            return SearchService.CreateAndInitializeQuery(context);
        }

        private static SearchSettingsBase GetSettings()
        {
            return new SearchSettingsBase
            {
                Root = ItemExtensions.GetItemByPath(Sitecore.Configuration.Settings.GetSetting(Constants.SettingsItems.MhpDevelopmentsRootPath)),
                Templates = new[] { Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusDevelopmentPage }
            };
        }
    }
}