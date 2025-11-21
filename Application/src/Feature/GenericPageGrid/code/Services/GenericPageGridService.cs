using BG.Feature.GenericPageGrid.Model;
using BG.Feature.GenericPageGrid.Repositories;
using BG.Foundation.AzureSearch.Models.AzureSearch;
using BG.Foundation.AzureSearch.Services.AzureSearch;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using Sitecore.ContentSearch;
using Sitecore.ContentSearch.Linq;
using Sitecore.Data.Items;
using System.Linq;
using System.Web.Mvc;

namespace BG.Feature.GenericPageGrid.Services
{
    public class GenericPageGridService : IGenericPageGridService
    {
        private readonly int _defaultNoOfItemsPerPage =
            int.Parse(Sitecore.Configuration.Settings.GetSetting(Constants.SettingsItems.GenericPageGridNoOfItemsPerPage, "9"));

        private readonly IGenericPageGridRepository _genericPageGridRepository;

        private SearchIndexResolver SearchIndexResolver { get; }

        private SearchService<GenericGridPageSearchResultItem> SearchService { get; }

        public GenericPageGridService(IGenericPageGridRepository genericPageGridRepository)
        {
            _genericPageGridRepository = genericPageGridRepository;
            SearchIndexResolver = DependencyResolver.Current.GetService<SearchIndexResolver>();
            SearchService = new SearchService<GenericGridPageSearchResultItem>(GetSettings());
        }

        public Item GetGridSource()
        {
            return _genericPageGridRepository.GetGridSource();
        }

        public GenericPageGridResults SearchGridItems(IGenericPageGridQuery query)
        {
            using (var context = GetSearchContext(SearchService.ContextItem))
            {
                var queryable = CreateAndInitializeQuery(context);

                var sourceId = query.SourceItemID;
                queryable = queryable.Where(x => x.Parent == sourceId);

                queryable = queryable.OrderByDescending(i => i.UpdatedDate);

                queryable = SearchService.AddPaging(queryable, query, _defaultNoOfItemsPerPage);

                var results = queryable.GetResults();

                if (results != null && results.Hits.Any())
                {
                    return PopulateGridResults(results);
                }
            }

            return null;
        }

        private GenericPageGridResults PopulateGridResults(SearchResults<GenericGridPageSearchResultItem> results)
        {
            return new GenericPageGridResults
            {
                TotalNumberResults = results.TotalSearchResults,
                GenericGridItems = results.Hits
                    .Select(i => _genericPageGridRepository.GetGridItem(i.Document))
                    .Where(i => i != null)
                    .ToList()
            };
        }

        protected virtual IProviderSearchContext GetSearchContext(SitecoreIndexableItem item)
        {
            return SearchIndexResolver.GetIndex(item).CreateSearchContext();
        }

        private static SearchSettingsBase GetSettings()
        {
            return new SearchSettingsBase
            {
                Root = ItemExtensions.GetItemByPath(Sitecore.Configuration.Settings.GetSetting(Constants.SettingsItems.GenericPageGridRoot)),
                Templates = new[]
                 {
                     Foundation.BaseTemplates.Templates.BgWebsite.Page.ID,
                     Foundation.BaseTemplates.Templates.BgWebsite.BasePage.ID
                 }
            };
        }

        private IQueryable<GenericGridPageSearchResultItem> CreateAndInitializeQuery(IProviderSearchContext context)
        {
            return SearchService.CreateAndInitializeQuery(context);
        }
    }
}