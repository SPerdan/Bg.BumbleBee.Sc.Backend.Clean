using BG.Feature.Developments.Models.DevelopmentsSearch;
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
    public class CommercialUnitsSearchService : ICommercialUnitsSearchService
    {
        private SearchService<CommercialUnitsSearchResultItem> SearchService { get; }

        private SearchIndexResolver SearchIndexResolver { get; }

        public CommercialUnitsSearchService()
        {
            SearchIndexResolver = DependencyResolver.Current.GetService<SearchIndexResolver>();
            SearchService = new SearchService<CommercialUnitsSearchResultItem>(GetSettings());
        }

        public IEnumerable<CommercialUnitItem> SearchCommercialUnits(ICommercialUnitsQuery query)
        {
            using (var context = GetSearchContext(SearchService.ContextItem))
            {
                var queryable = CreateAndInitializeQuery(context);

                queryable = OrderDevelopmentsByName(queryable);

                var results = queryable.GetResults();

                if (results != null && results.Hits.Any())
                {
                    return results.Hits
                        .Select(i => new CommercialUnitItem
                        {
                            CommercialUnitId = i.Document.PageId
                        });
                }
            }

            return new List<CommercialUnitItem>();
        }

        protected virtual IProviderSearchContext GetSearchContext(SitecoreIndexableItem item)
        {
            return SearchIndexResolver.GetIndex(item).CreateSearchContext();
        }

        private IQueryable<CommercialUnitsSearchResultItem> CreateAndInitializeQuery(IProviderSearchContext context)
        {
            return SearchService.CreateAndInitializeQuery(context);
        }

        private static IQueryable<CommercialUnitsSearchResultItem> OrderDevelopmentsByName(IQueryable<CommercialUnitsSearchResultItem> queryable)
        {
            return queryable.OrderBy(i => i.Name);
        }

        private static SearchSettingsBase GetSettings()
        {
            return new SearchSettingsBase
            {
                Root = ItemExtensions.GetItemByPath(Sitecore.Configuration.Settings.GetSetting(Constants.SettingsItems.DevelopmentsRootPath)),
                Templates = new[] { Templates.Pages.CommercialUnitPage.ID }
            };
        }
    }
}