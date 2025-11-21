using BG.Feature.Inspiration.Models;
using BG.Feature.Inspiration.Repositories;
using BG.Foundation.AzureSearch.Models.AzureSearch;
using BG.Foundation.AzureSearch.Services.AzureSearch;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using Sitecore.ContentSearch;
using Sitecore.ContentSearch.Linq;
using Sitecore.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace BG.Feature.Inspiration.Services
{
    public class InspirationService : IInspirationService
    {
        private readonly IInspirationRepository _inspirationRepository;

        public InspirationService(IInspirationRepository inspirationRepository)
        {
            _inspirationRepository = inspirationRepository;

            SearchIndexResolver = DependencyResolver.Current.GetService<SearchIndexResolver>();
            SearchService = new SearchService<InspirationSearchResultItem>(GetSettings());
        }

        private SearchIndexResolver SearchIndexResolver { get; }
        private SearchService<InspirationSearchResultItem> SearchService { get; }

        public string GetDefaultSelectedDevelopment(string path)
        {
            return _inspirationRepository.GetSelectedDevelopment(path);
        }

        /// <summary>
        /// Only returns developments that are associated with Inspiration articles
        /// </summary>
        /// <returns>A List of InspirationFilter objects</returns>
        public virtual List<InspirationFilter> GetFullDevelopmentsFilter()
        {
            var returnDevelopmentsFilters = new List<InspirationFilter>();

            var inspirationDevelopmentsLists = GetAssociatedInspirationDevelopments().Select(i => i.Document.InspirationDevelopments);

            var inspirationDevelopments = new List<ID>();

            foreach (var itemDevelopmentsList in inspirationDevelopmentsLists)
            {
                inspirationDevelopments.AddRange(itemDevelopmentsList);
            }

            foreach (var developmentId in inspirationDevelopments.Distinct().ToList())
            {
                var developmentFilter = _inspirationRepository.GetInspirationFilter(developmentId);

                if (developmentFilter != null)
                {
                    returnDevelopmentsFilters.Add(developmentFilter);
                }
            }

            return returnDevelopmentsFilters.OrderBy(i => i.FilterValue).ToList();
        }

        public InspirationFilters PopulateFilters(IInspirationQuery query, FacetResults facets)
        {
            // Get top menu filter items
            var inspirationFilters = _inspirationRepository.GetInspirationFiltersTopMenuItems();

            if (
                (query.SelectedDevelopment != Constants.AllFilters.AllDevelopments || query.SelectedCategory != Constants.AllFilters.AllCategories)
                &&
                (facets?.Categories != null && facets.Categories.Any())
                )
            {
                return PopulateFiltersBasedOnFacets(inspirationFilters, facets, query);
            }

            inspirationFilters.Developments.AddRange(GetFullDevelopmentsFilter());
            inspirationFilters.Categories.MenuGroups = _inspirationRepository.GetFullCategoriesFilter();

            return inspirationFilters;
        }

        public InspirationResults SearchInspiration(IInspirationQuery query)
        {
            using (var context = GetSearchContext(SearchService.ContextItem))
            {
                var queryable = CreateAndInitializeQuery(context);
                var inspirationResults = new InspirationResults();

                queryable = FilterOnText(queryable, query);
                queryable = FilterOnDevelopments(queryable, query);
                queryable = FilterOnCategories(queryable, query);

                queryable = ApplyFacets(queryable);

                queryable = OrderByDate(queryable);
                queryable = AddPaging(queryable, query);

                var results = queryable.GetResults();

                if (results != null && results.Hits.Any())
                {
                    inspirationResults = PopulateInspirationResults(results);
                }

                inspirationResults.InspirationFilters = PopulateFilters(query, results?.Facets);

                return inspirationResults;
            }
        }

        protected virtual IProviderSearchContext GetSearchContext(SitecoreIndexableItem item)
        {
            return SearchIndexResolver.GetIndex(item).CreateSearchContext();
        }

        private static IQueryable<InspirationSearchResultItem> AddPaging(IQueryable<InspirationSearchResultItem> queryable, IInspirationQuery query)
        {
            var defaultNoOfItemsPerPage = int.Parse(Sitecore.Configuration.Settings.GetSetting(Constants.SettingsItems.InspirationArticlesPerPageDefaultNumber));

            query.Page = query.Page < 1 ? 0 : query.Page - 1;
            query.NoOfItemsPerPage = query.NoOfItemsPerPage < 1 ? defaultNoOfItemsPerPage : query.NoOfItemsPerPage;

            return queryable.Page(query.Page, query.NoOfItemsPerPage);
        }

        private static IQueryable<InspirationSearchResultItem> ApplyFacets(IQueryable<InspirationSearchResultItem> queryable)
        {
            queryable = queryable.FacetOn(i => i.InspirationDevelopments);
            queryable = queryable.FacetOn(i => i.InspirationCategories);

            return queryable;
        }

        private static IQueryable<InspirationSearchResultItem> FilterOnCategories(IQueryable<InspirationSearchResultItem> queryable, IInspirationQuery query)
        {
            var isId = ID.TryParse(query.SelectedCategory, out var categoryId);

            if (!isId || query.SelectedCategory == Constants.AllFilters.AllCategories)
            {
                return queryable;
            }

            return queryable.Where(i => i.InspirationCategories.Contains(categoryId));
        }

        private static IQueryable<InspirationSearchResultItem> FilterOnText(IQueryable<InspirationSearchResultItem> queryable, IInspirationQuery query)
        {
            return string.IsNullOrWhiteSpace(query.QueryText) ? queryable : queryable.Where(i => i.InspirationTitle.Equals(query.QueryText) || i.InspirationDescription.Equals(query.QueryText));
        }

        private static SearchSettingsBase GetSettings()
        {
            return new SearchSettingsBase
            {
                Root = ItemExtensions.GetItemByPath(Sitecore.Configuration.Settings.GetSetting(Constants.SettingsItems.InspirationRootPath)),
                Templates = new[] { Templates.InspirationArticle.ID }
            };
        }

        private static IQueryable<InspirationSearchResultItem> OrderByDate(IQueryable<InspirationSearchResultItem> queryable)
        {
            queryable = queryable.OrderByDescending(item => item.UpdatedDate);
            return queryable;
        }

        private IQueryable<InspirationSearchResultItem> CreateAndInitializeQuery(IProviderSearchContext context)
        {
            return SearchService.CreateAndInitializeQuery(context);
        }

        private IQueryable<InspirationSearchResultItem> FilterOnDevelopments(IQueryable<InspirationSearchResultItem> queryable, IInspirationQuery query)
        {
            var isId = ID.TryParse(query.SelectedDevelopment, out var developmentId);

            if (!isId || query.SelectedDevelopment == Constants.AllFilters.AllDevelopments)
            {
                return queryable;
            }

            if (query.SelectedDevelopment != Constants.AllFilters.AllDevelopments)
            {
                return queryable.Where(i => i.InspirationDevelopments.Contains(developmentId));
            }

            return queryable;
        }

        private SearchResults<InspirationSearchResultItem> GetAssociatedInspirationDevelopments()
        {
            using (var context = GetSearchContext(SearchService.ContextItem))
            {
                var queryable = CreateAndInitializeQuery(context);

                queryable = queryable.Where(i => i.HasInspirationDevelopments);

                var results = queryable.GetResults();

                return results;
            }
        }

        private Dictionary<string, List<InspirationFilter>> GetRefinedCategoriesFilter(IInspirationQuery query)
        {
            var isId = ID.TryParse(query.SelectedDevelopment, out var developmentId);

            using (var context = GetSearchContext(SearchService.ContextItem))
            {
                var queryable = CreateAndInitializeQuery(context);

                queryable = queryable.Where(i => i.InspirationDevelopments.Contains(developmentId));
                queryable = queryable.FacetOn(i => i.InspirationCategories);

                var results = queryable.GetResults();

                var categoryFacet = results.Facets.Categories.Find(i => i.Name == Constants.FilterCategories.InspirationCategories);

                return _inspirationRepository.GetRefinedCategoriesFilter(categoryFacet);
            }
        }

        private bool IsId(string selectedValue)
        {
            return ID.TryParse(selectedValue, out _);
        }

        private InspirationFilters PopulateFiltersBasedOnFacets(InspirationFilters inspirationfilters, FacetResults facets, IInspirationQuery query)
        {
            var isDevelopmentId = IsId(query.SelectedDevelopment);
            var isCategoryId = IsId(query.SelectedCategory);

            var categoryFacet = facets.Categories.Find(i => i.Name == Constants.FilterCategories.InspirationCategories);
            var developmentsFacet = facets.Categories.Find(i => i.Name == Constants.FilterCategories.InspirationDevelopments);

            if (!string.IsNullOrWhiteSpace(query.QueryText))
            {
                return PopulateFiltersFromTextSearch(facets, inspirationfilters);
            }

            if (isDevelopmentId && !isCategoryId)
            {
                return PopulateFiltersBasedOnSelectedDevelopment(inspirationfilters, categoryFacet);
            }

            if (!isDevelopmentId && isCategoryId)
            {
                return PopulateFiltersBasedOnSelectedCategory(inspirationfilters, developmentsFacet);
            }

            // More than one filter was selected; the Category menu will show all available selections for the Development chosen.
            inspirationfilters.Developments.AddRange(PopulateFiltersList(developmentsFacet));
            inspirationfilters.Categories.MenuGroups = GetRefinedCategoriesFilter(query);

            return inspirationfilters;
        }

        private InspirationFilters PopulateFiltersBasedOnSelectedCategory(InspirationFilters inspirationFilters, FacetCategory developmentsFacet)
        {
            inspirationFilters.Developments.AddRange(PopulateFiltersList(developmentsFacet));
            inspirationFilters.Categories.MenuGroups = _inspirationRepository.GetFullCategoriesFilter();

            return inspirationFilters;
        }

        private InspirationFilters PopulateFiltersBasedOnSelectedDevelopment(InspirationFilters inspirationfilters, FacetCategory categoryFacet)
        {
            inspirationfilters.Categories.MenuGroups = _inspirationRepository.GetRefinedCategoriesFilter(categoryFacet);

            inspirationfilters.Developments.AddRange(GetFullDevelopmentsFilter());

            return inspirationfilters;
        }

        private InspirationFilters PopulateFiltersFromTextSearch(FacetResults facets, InspirationFilters inspirationfilters)
        {
            foreach (var category in facets.Categories)
            {
                switch (category.Name)
                {
                    case Constants.FilterCategories.InspirationDevelopments:
                        var developments = PopulateFiltersList(category);
                        inspirationfilters.Developments.AddRange(developments);
                        break;

                    case Constants.FilterCategories.InspirationCategories:
                        inspirationfilters.Categories.MenuGroups = _inspirationRepository.GetRefinedCategoriesFilter(category);
                        break;
                }
            }

            return inspirationfilters;
        }

        private IEnumerable<InspirationFilter> PopulateFiltersList(FacetCategory category)
        {
            return category
                        .Values
                        .Select(categoryVal => ID.Parse(categoryVal.Name))
                        .Select(categoryId => _inspirationRepository.GetInspirationFilter(categoryId))
                        .Where(filter => filter != null)
                        .OrderBy(x => x.FilterValue)
                        .ToList();
        }

        private InspirationResults PopulateInspirationResults(SearchResults<InspirationSearchResultItem> results)
        {
            return new InspirationResults
            {
                TotalNoOfItems = results.TotalSearchResults,
                NoOfItemsPerPage = results.Count(),
                InspirationItems = results.Hits
                                            .Select(i => _inspirationRepository.GetInspirationItem(i.Document))
                                            .Where(i => i != null)
                                            .ToList()
            };
        }
    }
}