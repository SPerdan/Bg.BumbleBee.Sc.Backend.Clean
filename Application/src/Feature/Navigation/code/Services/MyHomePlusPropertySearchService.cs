using BG.Feature.Navigation.Models.MhpPropertiesSearch;
using BG.Foundation.AzureSearch.Models.AzureSearch;
using BG.Foundation.AzureSearch.Services.AzureSearch;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using Sitecore.ContentSearch;
using Sitecore.ContentSearch.Linq;
using Sitecore.Data.Items;
using System.Linq;
using System.Web.Mvc;

namespace BG.Feature.Navigation.Services
{
    public class MyHomePlusPropertySearchService : IMyHomePlusPropertySearchService
    {
        private SearchIndexResolver SearchIndexResolver { get; }

        private SearchService<MhpPropertySearchResultItem> SearchService { get; }

        public MyHomePlusPropertySearchService()
        {
            SearchIndexResolver = DependencyResolver.Current.GetService<SearchIndexResolver>();

            SearchService = new SearchService<MhpPropertySearchResultItem>(GetSettings());
        }

        public Item SearchProperty(IMhpPropertySearchQuery query)
        {
            using (var context = GetSearchContext(SearchService.ContextItem))
            {
                var queryable = CreateAndInitializeQuery(context);

                queryable = FilterPropertiesOnPlotCode(queryable, query);
                queryable = FilterPropertiesOnSiteCode(queryable, query);

                var results = queryable.GetResults();

                if (results != null && results.Hits.Any())
                {
                    return results.Hits.FirstOrDefault()?.Document.GetItem();
                }
            }

            return null;
        }

        protected virtual IProviderSearchContext GetSearchContext(SitecoreIndexableItem item)
        {
            return SearchIndexResolver.GetIndex(item).CreateSearchContext();
        }

        private IQueryable<MhpPropertySearchResultItem> CreateAndInitializeQuery(IProviderSearchContext context)
        {
            return SearchService.CreateAndInitializeQuery(context);
        }

        private static IQueryable<MhpPropertySearchResultItem> FilterPropertiesOnPlotCode(IQueryable<MhpPropertySearchResultItem> queryable, IMhpPropertySearchQuery query)
        {
            return queryable.Where(i => i.PropertyPlotCode.Equals(query.PlotCode));
        }

        private static IQueryable<MhpPropertySearchResultItem> FilterPropertiesOnSiteCode(IQueryable<MhpPropertySearchResultItem> queryable, IMhpPropertySearchQuery query)
        {
            return queryable.Where(i => i.PropertySiteCode.Equals(query.SiteCode));
        }

        private static SearchSettingsBase GetSettings()
        {
            return new SearchSettingsBase
            {
                Root = ItemExtensions.GetItemByPath(Sitecore.Configuration.Settings.GetSetting(Constants.SettingsItems.MhpDevelopmentsRootPath)),
                Templates = new[]
                {
                    Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusPropertyPage
                }
            };
        }
    }
}