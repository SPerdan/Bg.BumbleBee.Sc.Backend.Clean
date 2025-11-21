using BG.Feature.NewsAndInsights.Models;
using BG.Feature.NewsAndInsights.Repositories;
using BG.Foundation.AzureSearch.Models.AzureSearch;
using BG.Foundation.AzureSearch.Services.AzureSearch;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.Dictionary.Helpers;
using Sitecore.ContentSearch;
using Sitecore.ContentSearch.Linq;
using Sitecore.ContentSearch.Linq.Utilities;
using Sitecore.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Web.Mvc;

namespace BG.Feature.NewsAndInsights.Services
{
    public class NewsSearchService : INewsSearchService
    {
        private SearchService<NewsSearchResultItem> SearchService { get; }
        private SearchIndexResolver SearchIndexResolver { get; }

        private readonly INewsRepository _newsRepository;
        private readonly IDictionaryExtensions _dictionaryExtensions;

        public NewsSearchService(INewsRepository newsRepository, IDictionaryExtensions dictionaryExtensions)
        {
            _newsRepository = newsRepository;
            _dictionaryExtensions = dictionaryExtensions;

            SearchIndexResolver = DependencyResolver.Current.GetService<SearchIndexResolver>();
            SearchService = new SearchService<NewsSearchResultItem>(GetSettings());
        }

        public NewsResults SearchNews(INewsQuery query)
        {
            using (var context = GetSearchContext(SearchService.ContextItem))
            {
                var queryable = CreateAndInitializeQuery(context);

                var newsResults = new NewsResults();

                if (query.SelectedNews == Constants.AllFilters.AllBrands &&
                    query.SelectedCategory == Constants.AllFilters.NonCorporate)
                {
                    newsResults.NewsFilters = PopulateFilters(query, null);

                    return newsResults;
                }

                queryable = FilterOnText(queryable, query);
                queryable = FilterOnBrands(queryable, query);
                queryable = FilterOnDevelopments(queryable, query);
                queryable = FilterOnCategories(queryable, query);
                queryable = FilterOnTypes(queryable, query);

                queryable = ApplyFacets(queryable);

                queryable = OrderByDate(queryable);
                queryable = AddPaging(queryable, query);

                var results = queryable.GetResults();

                if (results != null && results.Hits.Any())
                {
                    newsResults = PopulateNewsResults(results);
                }

                var facets = results?.Facets;

                newsResults.NewsFilters = PopulateFilters(query, facets);

                return newsResults;
            }
        }

        public NewsResults SearchRelatedLatestNews(INewsQuery query)
        {
            using (var context = GetSearchContext(SearchService.ContextItem))
            {
                var queryable = CreateAndInitializeQuery(context);

                var newsResults = new NewsResults();

                queryable = FilterOnNewsId(queryable, query);
                queryable = FilterOnAlreadySearchedNewsIds(queryable, query);
                queryable = FilterOnHasCategories(queryable, query);

                var expression = PredicateBuilder.False<NewsSearchResultItem>();

                expression = GetCategoriesPredicates(expression, query);
                expression = GetDevelopmentsPredicates(expression, query);
                expression = GetBrandsPredicates(expression, query);

                queryable = queryable.Where(expression);

                queryable = OrderByDate(queryable);
                queryable = queryable.Take(query.NoOfResults);

                var results = queryable.GetResults();

                if (results != null && results.Hits.Any())
                {
                    newsResults = PopulateNewsResults(results);
                }

                return newsResults;
            }
        }

        public string GetDefaultSelectedNews(string path)
        {
            return _newsRepository.GetSelectedNews(path);
        }

        public Filters PopulateFilters(INewsQuery query, FacetResults facets)
        {
            var showNonCorporate = (query.SelectedNews != Constants.AllFilters.AllBrands)
                                   || (query.SelectedNews == Constants.AllFilters.AllBrands && query.SelectedCategory == Constants.AllFilters.NonCorporate);

            // First we set special items: AllNews, AllBrands, AllCategories and AllTypes
            var filters = _newsRepository.GetAllNewsFilters();

            filters.BrandNews = _dictionaryExtensions.Dictionary("/BrandNews", "Brand News");
            filters.DevelopmentNews = _dictionaryExtensions.Dictionary("/DevelopmentNews", "Development News");

            // the only case when we are populating filters from Sitecore
            if ((query.SelectedNews == Constants.AllFilters.AllBrands || query.SelectedNews == Constants.AllFilters.AllNews) &&
                query.SelectedCategory == Constants.AllFilters.AllCategories &&
                query.SelectedType == Constants.AllFilters.AllTypes &&
                string.IsNullOrWhiteSpace(query.QueryText))
            {
                return PopulateFiltersFromSitecore(filters, showNonCorporate);
            }

            if (facets?.Categories != null && facets.Categories.Any())
            {
                return PopulateFiltersBasedOnFacets(filters, facets, query, showNonCorporate);
            }

            //we got here because no results were returned from search => we have no facets => we should return all filters
            var noFacetBrands = _newsRepository.GetFilters(Constants.SettingsItems.NewsBrandsFilterFolderPath, Foundation.BaseTemplates.Templates.Brand.Fields.Name);
            filters.Brands.AddRange(noFacetBrands);

            var noFacetDevelopments = _newsRepository.GetFilters(Constants.SettingsItems.NewsDevelopmentsFilterFolderPath, Templates.NewsFilter.Fields.Text);
            filters.Developments.AddRange(noFacetDevelopments);

            if (query.SelectedCategory != Constants.AllFilters.NonCorporate)
            {
                var noFacetCategories = _newsRepository.GetFilters(Constants.SettingsItems.NewsCategoriesFilterFolderPath, Templates.NewsFilter.Fields.Text);
                filters.Categories.AddRange(noFacetCategories);
            }

            if (showNonCorporate)
            {
                filters.Categories = _newsRepository.GetNonCorporateFilter(filters.Categories);
            }

            var noFacetTypes = _newsRepository.GetFilters(Constants.SettingsItems.NewsTypesFilterFolderPath, Templates.NewsFilter.Fields.Text);
            filters.Types.AddRange(noFacetTypes);

            return filters;
        }

        public Filters GetAllFilters()
        {
            int.TryParse(Constants.CodeSettings.DefaultNoOfArticlesPerPage, out int noOfResults);

            var query = new NewsQuery
            {
                Page = 1,
                NoOfResults = noOfResults,
                SelectedNews = string.Empty,
                SelectedCategory = string.Empty,
                SelectedType = string.Empty,
                QueryText = string.Empty
            };

            return PopulateFilters(query, null);
        }

        private Filters PopulateFiltersFromSitecore(Filters filters, bool showNonCorporate)
        {
            var brands = _newsRepository.GetFilters(Constants.SettingsItems.NewsBrandsFilterFolderPath, Foundation.BaseTemplates.Templates.Brand.Fields.Name);
            filters.Brands.AddRange(brands);

            var developments = _newsRepository.GetFilters(Constants.SettingsItems.NewsDevelopmentsFilterFolderPath, Templates.NewsFilter.Fields.Text);
            filters.Developments.AddRange(developments);

            var categories = _newsRepository.GetFilters(Constants.SettingsItems.NewsCategoriesFilterFolderPath, Templates.NewsFilter.Fields.Text);
            filters.Categories.AddRange(categories);

            if (showNonCorporate)
            {
                filters.Categories = _newsRepository.GetNonCorporateFilter(filters.Categories);
            }

            var types = _newsRepository.GetFilters(Constants.SettingsItems.NewsTypesFilterFolderPath, Templates.NewsFilter.Fields.Text);
            filters.Types.AddRange(types);

            return filters;
        }

        private Filters PopulateFiltersFromSearch(FacetResults facets, Filters filters)
        {
            foreach (var category in facets.Categories)
            {
                switch (category.Name)
                {
                    case Constants.FilterCategories.Types:
                        var types = PopulateFiltersList(category);
                        filters.Types.AddRange(types);
                        break;

                    case Constants.FilterCategories.Brands:
                        var brands = PopulateFiltersList(category);
                        filters.Brands.AddRange(brands);
                        break;

                    case Constants.FilterCategories.Developments:
                        var developments = PopulateFiltersList(category);
                        filters.Developments.AddRange(developments);
                        break;

                    case Constants.FilterCategories.Categories:
                        var categories = PopulateFiltersList(category);
                        filters.Categories.AddRange(categories);
                        break;
                }
            }

            return filters;
        }

        private Filters PopulateFiltersBasedOnFacets(Filters filters, FacetResults facets, INewsQuery query, bool showNonCorporate)
        {
            var isNewsId = IsId(query.SelectedNews);
            var isCategoryId = IsId(query.SelectedCategory);
            var isTypeId = IsId(query.SelectedType);

            var typeFacet = facets.Categories.FirstOrDefault(i => i.Name == Constants.FilterCategories.Types);
            var categoryFacet = facets.Categories.FirstOrDefault(i => i.Name == Constants.FilterCategories.Categories);
            var brandsFacet = facets.Categories.FirstOrDefault(i => i.Name == Constants.FilterCategories.Brands);
            var developmentsFacet = facets.Categories.FirstOrDefault(i => i.Name == Constants.FilterCategories.Developments);

            if (!string.IsNullOrWhiteSpace(query.QueryText))
            {
                return PopulateFiltersFromSearch(facets, filters);
            }

            if (isNewsId && !isCategoryId && !isTypeId)
            {
                return PopulateFiltersBasedOnSelectedNews(filters, showNonCorporate, typeFacet, categoryFacet);
            }

            if (!isNewsId && isCategoryId && !isTypeId)
            {
                return PopulateFiltersBasedOnSelectedCategory(filters, showNonCorporate, brandsFacet,
                    developmentsFacet, typeFacet);
            }

            if (!isNewsId && !isCategoryId && isTypeId)
            {
                return PopulateFiltersBasedOnSelectedType(filters, showNonCorporate, brandsFacet, developmentsFacet,
                    categoryFacet);
            }

            //if we got so far, it means that more than one filter was selected => we return all filters from search in this case.
            filters.Brands.AddRange(PopulateFiltersList(brandsFacet));
            filters.Developments.AddRange(PopulateFiltersList(developmentsFacet));
            filters.Categories.AddRange(PopulateFiltersList(categoryFacet));

            if (showNonCorporate || (query.SelectedNews == Constants.AllFilters.AllBrands && query.SelectedCategory == Constants.AllFilters.NonCorporate))
            {
                filters.Categories = _newsRepository.GetNonCorporateFilter(filters.Categories);
            }

            filters.Types.AddRange(PopulateFiltersList(typeFacet));
            return filters;
        }

        private Filters PopulateFiltersBasedOnSelectedNews(Filters filters, bool showNonCorporate, FacetCategory typeFacet, FacetCategory categoryFacet)
        {
            filters.Types.AddRange(PopulateFiltersList(typeFacet));
            filters.Categories.AddRange(PopulateFiltersList(categoryFacet));

            if (showNonCorporate)
            {
                filters.Categories = _newsRepository.GetNonCorporateFilter(filters.Categories);
            }

            var brands = _newsRepository.GetFilters(Constants.SettingsItems.NewsBrandsFilterFolderPath, Foundation.BaseTemplates.Templates.Brand.Fields.Name);
            filters.Brands.AddRange(brands);

            var developments = _newsRepository.GetFilters(Constants.SettingsItems.NewsDevelopmentsFilterFolderPath, Templates.NewsFilter.Fields.Text);
            filters.Developments.AddRange(developments);

            return filters;
        }

        private Filters PopulateFiltersBasedOnSelectedCategory(Filters filters, bool showNonCorporate, FacetCategory brandsFacet, FacetCategory developmentsFacet, FacetCategory typeFacet)
        {
            filters.Brands.AddRange(PopulateFiltersList(brandsFacet));
            filters.Developments.AddRange(PopulateFiltersList(developmentsFacet));
            filters.Types.AddRange(PopulateFiltersList(typeFacet));

            var categories = _newsRepository.GetFilters(Constants.SettingsItems.NewsCategoriesFilterFolderPath, Templates.NewsFilter.Fields.Text);
            filters.Categories.AddRange(categories);

            if (showNonCorporate)
            {
                filters.Categories = _newsRepository.GetNonCorporateFilter(filters.Categories);
            }

            return filters;
        }

        private Filters PopulateFiltersBasedOnSelectedType(Filters filters, bool showNonCorporate, FacetCategory brandsFacet, FacetCategory developmentsFacet, FacetCategory categoryFacet)
        {
            filters.Brands.AddRange(PopulateFiltersList(brandsFacet));
            filters.Developments.AddRange(PopulateFiltersList(developmentsFacet));
            filters.Categories.AddRange(PopulateFiltersList(categoryFacet));

            if (showNonCorporate)
            {
                filters.Categories = _newsRepository.GetNonCorporateFilter(filters.Categories);
            }

            var types = _newsRepository.GetFilters(Constants.SettingsItems.NewsTypesFilterFolderPath, Templates.NewsFilter.Fields.Text);
            filters.Types.AddRange(types);

            return filters;
        }

        private NewsResults PopulateNewsResults(SearchResults<NewsSearchResultItem> results)
        {
            return new NewsResults
            {
                TotalNoOfItems = results.TotalSearchResults,
                NewsItems = results.Hits
                    .Select(i => _newsRepository.GetNewsItem(i.Document))
                    .Where(i => i != null)
                    .ToList()
            };
        }

        private IEnumerable<NewsFilter> PopulateFiltersList(FacetCategory category)
        {
            return category.Values.
                Select(categoryVal => ID.Parse(categoryVal.Name)).
                Select(categoryId => _newsRepository.GetNewsFilter(categoryId)).
                Where(filter => filter != null).OrderBy(x => x.FilterValue).ToList();
        }

        protected virtual IProviderSearchContext GetSearchContext(SitecoreIndexableItem item)
        {
            return SearchIndexResolver.GetIndex(item).CreateSearchContext();
        }

        private IQueryable<NewsSearchResultItem> CreateAndInitializeQuery(IProviderSearchContext context)
        {
            return SearchService.CreateAndInitializeQuery(context);
        }

        private static IQueryable<NewsSearchResultItem> OrderByDate(IQueryable<NewsSearchResultItem> queryable)
        {
            queryable = queryable.OrderByDescending(item => item.UpdatedDate);
            return queryable;
        }

        private static IQueryable<NewsSearchResultItem> AddPaging(IQueryable<NewsSearchResultItem> queryable, INewsQuery query)
        {
            var defaultNoOfItemsPerPage = int.Parse(Sitecore.Configuration.Settings.GetSetting(Constants.SettingsItems.DefaultNumberOfNewsItemsPerPage));
            var maxNoOfItemsPerPage = int.Parse(Sitecore.Configuration.Settings.GetSetting(Constants.SettingsItems.MaxNumberOfNewsItemsPerPage));

            return queryable.Page(query.Page < 1 ? 0 : query.Page - 1,
                query.NoOfResults < 1 || query.NoOfResults > maxNoOfItemsPerPage ? defaultNoOfItemsPerPage : query.NoOfResults);
        }

        private static IQueryable<NewsSearchResultItem> ApplyFacets(IQueryable<NewsSearchResultItem> queryable)
        {
            queryable = queryable.FacetOn(i => i.Brands);
            queryable = queryable.FacetOn(i => i.Developments);
            queryable = queryable.FacetOn(i => i.Categories);
            queryable = queryable.FacetOn(i => i.ContentTypes);

            return queryable;
        }

        private IQueryable<NewsSearchResultItem> FilterOnBrands(IQueryable<NewsSearchResultItem> queryable, INewsQuery query)
        {
            var isId = ID.TryParse(query.SelectedNews, out var brandId);
            var isBrand = _newsRepository.IsBrand(brandId);

            if (!isId && query.SelectedNews == Constants.AllFilters.AllNews || isId && !isBrand)
            {
                return queryable;
            }

            // if SelectedNews is set to All Brands, return all Items that have at least one brand selected.
            return query.SelectedNews == Constants.AllFilters.AllBrands ? queryable.Where(i => i.HasBrands) : queryable.Where(i => i.Brands.Contains(brandId));
        }

        private IQueryable<NewsSearchResultItem> FilterOnDevelopments(IQueryable<NewsSearchResultItem> queryable, INewsQuery query)
        {
            var isId = ID.TryParse(query.SelectedNews, out var developmentId);
            var isBrand = _newsRepository.IsBrand(developmentId);

            if (!isId || query.SelectedNews == Constants.AllFilters.AllNews || query.SelectedNews == Constants.AllFilters.AllBrands || isBrand)
            {
                return queryable;
            }

            return query.SelectedNews != Constants.AllFilters.AllNews ? queryable.Where(i => i.Developments.Contains(developmentId)) : queryable;
        }

        private static IQueryable<NewsSearchResultItem> FilterOnCategories(IQueryable<NewsSearchResultItem> queryable, INewsQuery query)
        {
            var isId = ID.TryParse(query.SelectedCategory, out var categoryId);

            if (query.SelectedCategory == Constants.AllFilters.NonCorporate && query.SelectedNews != Constants.AllFilters.AllBrands)
            {
                return queryable.Where(i => !i.HasCategories);
            }

            if (query.SelectedNews == Constants.AllFilters.AllBrands &&
                query.SelectedCategory == Constants.AllFilters.AllCategories)
            {
                return queryable.Where(i => i.HasCategories);
            }

            if ((query.SelectedNews != Constants.AllFilters.AllBrands &&
                query.SelectedCategory == Constants.AllFilters.AllCategories) || query.SelectedCategory == Constants.AllFilters.AllCategories || !isId)
            {
                return queryable;
            }

            return queryable.Where(i => i.Categories.Contains(categoryId));
        }

        private static IQueryable<NewsSearchResultItem> FilterOnTypes(IQueryable<NewsSearchResultItem> queryable, INewsQuery query)
        {
            var isId = ID.TryParse(query.SelectedType, out var typeId);

            // if SelectedType is set to All Types, then the results must have at least one type selected.
            return query.SelectedType == Constants.AllFilters.AllTypes || !isId ?
                queryable.Where(i => i.HasTypes) :
                queryable.Where(i => i.ContentTypes.Contains(typeId));
        }

        private static IQueryable<NewsSearchResultItem> FilterOnText(IQueryable<NewsSearchResultItem> queryable, INewsQuery query)
        {
            return string.IsNullOrWhiteSpace(query.QueryText) ? queryable : queryable.Where(i => i.NewsTitle.Equals(query.QueryText) || i.NewsDescription.Equals(query.QueryText));
        }

        private Expression<Func<NewsSearchResultItem, bool>> GetCategoriesPredicates(Expression<Func<NewsSearchResultItem, bool>> expression, INewsQuery query)
        {
            if (query.CurrentItemSelectedCategories.Any())
            {
                foreach (var category in query.CurrentItemSelectedCategories)
                {
                    expression = ID.IsNullOrEmpty(category) ? expression : expression.Or(i => i.Categories.Contains(category));
                }
            }

            return expression;
        }

        private static Expression<Func<NewsSearchResultItem, bool>> GetDevelopmentsPredicates(Expression<Func<NewsSearchResultItem, bool>> expression, INewsQuery query)
        {
            if (query.CurrentItemSelectedDevelopments.Any())
            {
                foreach (var development in query.CurrentItemSelectedDevelopments)
                {
                    expression = ID.IsNullOrEmpty(development) ? expression : expression.Or(i => i.Developments.Contains(development));
                }
            }

            return expression;
        }

        private static Expression<Func<NewsSearchResultItem, bool>> GetBrandsPredicates(Expression<Func<NewsSearchResultItem, bool>> expression, INewsQuery query)
        {
            if (query.CurrentItemSelectedBrands.Any())
            {
                foreach (var brand in query.CurrentItemSelectedBrands)
                {
                    expression = ID.IsNullOrEmpty(brand) ? expression : expression.Or(i => i.Brands.Contains(brand));
                }
            }

            return expression;
        }

        private static IQueryable<NewsSearchResultItem> FilterOnHasCategories(IQueryable<NewsSearchResultItem> queryable, INewsQuery query)
        {
            return queryable.Where(i => i.HasCategories == query.CurrentItemHasCategories);
        }

        private static IQueryable<NewsSearchResultItem> FilterOnNewsId(IQueryable<NewsSearchResultItem> queryable, INewsQuery query)
        {
            return ID.IsNullOrEmpty(query.CurrentNewsId) ? queryable : queryable.Where(i => i.NewsId != query.CurrentNewsId);
        }

        private static IQueryable<NewsSearchResultItem> FilterOnAlreadySearchedNewsIds(IQueryable<NewsSearchResultItem> queryable, INewsQuery query)
        {
            if (query.AlreadySearchedNews.Any())
            {
                foreach (var alreadySelectedNewsId in query.AlreadySearchedNews)
                {
                    queryable = queryable.Where(i => i.NewsId != alreadySelectedNewsId);
                }
            }

            return queryable;
        }

        private static SearchSettingsBase GetSettings()
        {
            return new SearchSettingsBase
            {
                Root = ItemExtensions.GetItemByPath(Sitecore.Configuration.Settings.GetSetting(Constants.SettingsItems.NewsRootPath)),
                Templates = new[] { Templates.NewsArticle.ID }
            };
        }

        private bool IsId(string selectedValue)
        {
            return ID.TryParse(selectedValue, out _);
        }
    }
}