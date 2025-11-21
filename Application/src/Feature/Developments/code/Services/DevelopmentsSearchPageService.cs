using BG.Feature.Developments.Models.DevelopmentsSearchPage;
using BG.Feature.Developments.Models.PropertiesSearch;
using BG.Feature.Developments.Repositories;
using BG.Foundation.AzureSearch.Models.AzureSearch;
using BG.Foundation.AzureSearch.Services.AzureSearch;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using Sitecore.ContentSearch;
using Sitecore.ContentSearch.Linq;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using BG.Foundation.Utilities.Extensions;

namespace BG.Feature.Developments.Services
{
    public class DevelopmentsSearchPageService : IDevelopmentsSearchPageService
    {
        private readonly IDevelopmentsRepository _developmentsRepository;
        private readonly IPropertiesSearchService _propertiesSearchService;
        private SearchService<DevelopmentSearchPageResultItem> SearchService { get; }
        private SearchIndexResolver SearchIndexResolver { get; }

        public DevelopmentsSearchPageService(IDevelopmentsRepository developmentsRepository, IPropertiesSearchService propertiesSearchService)
        {
            _developmentsRepository = developmentsRepository;
            _propertiesSearchService = propertiesSearchService;

            SearchIndexResolver = DependencyResolver.Current.GetService<SearchIndexResolver>();
            SearchService = new SearchService<DevelopmentSearchPageResultItem>(GetSettings());
        }

        public IEnumerable<DevelopmentsSearchPageItem> SearchDevelopmentsSearchPageItems(IDevelopmentsSearchPageQuery query)
        {
            using (var context = GetSearchContext(SearchService.ContextItem))
            {
                var queryable = CreateAndInitializeQuery(context);

                queryable = FilterOnCoordinates(queryable);
                queryable = FilterOnRelatedDevelopmentId(queryable);
                queryable = FilterDevelopmentsOnCompletedStatus(queryable);
                queryable = FilterDevelopmentOnPropertyType(queryable, query);
                queryable = FilterDevelopmentOnPrice(queryable, query);

                queryable = queryable.OrderBy(i => i.PageTitle);

                var results = queryable.GetResults();

                if (results != null && results.Hits.Any())
                {
                    return FilterDevelopmentsOnProperties(results, query);
                }
            }

            return new List<DevelopmentsSearchPageItem>();
        }

        public string SearchDevelopmentName(string location)
        {
            using (var context = GetSearchContext(SearchService.ContextItem))
            {
                var queryable = CreateAndInitializeQuery(context);
                queryable = FilterOnDevelopmentPageTitle(queryable, location);
                queryable = queryable.Take(Constants.SearchResultsSettings.MaxNoOfResults);

                var results = queryable.GetResults();

                if (results != null && results.Hits.Any())
                {
                    var result = results.FirstOrDefault();
                    return result != null ? _developmentsRepository.GetDevelopmentUrl(result.Document.DevelopmentId) : string.Empty;
                }
            }

            return string.Empty;
        }

        protected virtual IProviderSearchContext GetSearchContext(SitecoreIndexableItem item)
        {
            return SearchIndexResolver.GetIndex(item).CreateSearchContext();
        }

        private IQueryable<DevelopmentSearchPageResultItem> CreateAndInitializeQuery(IProviderSearchContext context, bool isSearchDevelopmentName = false)
        {
            var queryable = SearchService.CreateAndInitializeQuery(context);

            if (!isSearchDevelopmentName)
            {
                queryable = SearchService.FilterOnLanguage(queryable);
            }

            return queryable;
        }

        private static IQueryable<DevelopmentSearchPageResultItem> FilterDevelopmentsOnCompletedStatus(IQueryable<DevelopmentSearchPageResultItem> queryable)
        {
            return queryable.Where(i => i.DevelopmentStatus != Constants.DevelopmentsListStatus.Completed);
        }

        private static IQueryable<DevelopmentSearchPageResultItem> FilterDevelopmentOnPropertyType(IQueryable<DevelopmentSearchPageResultItem> queryable, IDevelopmentsSearchPageQuery query)
        {
            return string.IsNullOrWhiteSpace(query.SelectedPropertyType)
                ? queryable
                : queryable.Where(i => i.DevelopmentPropertyTypes.Contains(query.SelectedPropertyType));
        }

        private static IQueryable<DevelopmentSearchPageResultItem> FilterDevelopmentOnPrice(IQueryable<DevelopmentSearchPageResultItem> queryable, IDevelopmentsSearchPageQuery query)
        {
            if (string.IsNullOrWhiteSpace(query.SelectedPrice))
            {
                return queryable;
            }

            if (query.SelectedPrice.Contains(Constants.SearchFilters.PricePlus))
            {
                var cleanPrice = query.SelectedPrice.Replace(Constants.SearchFilters.PricePlus, string.Empty);
                double.TryParse(cleanPrice, out var price);

                return queryable.Where(i => i.DevelopmentMaxPrice >= price);
            }

            double.TryParse(query.SelectedPrice, out var selectedPrice);
            return queryable.Where(i => i.DevelopmentMinPrice <= selectedPrice);
        }

        private static IQueryable<DevelopmentSearchPageResultItem> FilterOnDevelopmentPageTitle(IQueryable<DevelopmentSearchPageResultItem> queryable, string location)
        {
            return string.IsNullOrWhiteSpace(location) ? queryable : queryable.Where(i => i.ParsedDevelopmentName.Equals(location.ToLower().RemoveNonAlphaNumerics()));
        }

        private static IQueryable<DevelopmentSearchPageResultItem> FilterOnRelatedDevelopmentId(IQueryable<DevelopmentSearchPageResultItem> queryable)
        {
            return queryable.Where(i => i.DynamicsDevelopmentId != null);
        }

        private static IQueryable<DevelopmentSearchPageResultItem> FilterOnCoordinates(IQueryable<DevelopmentSearchPageResultItem> queryable)
        {
            return queryable.Where(i => i.DevelopmentLatitude != string.Empty &&i.DevelopmentLongitude != string.Empty);
        }

        private IEnumerable<DevelopmentsSearchPageItem> FilterDevelopmentsOnProperties(SearchResults<DevelopmentSearchPageResultItem> results, IDevelopmentsSearchPageQuery developmentsQuery)
        {
            var filteredDevelopments = new List<DevelopmentsSearchPageItem>();
            var developmentResults = results.Hits.Where(i
                => !string.IsNullOrWhiteSpace(i.Document.DynamicsDevelopmentId));

            foreach (var development in developmentResults)
            {
                var query = new PropertiesQuery
                {
                    DevelopmentId = development.Document.DynamicsDevelopmentId,
                    SelectedNoOfBedrooms = developmentsQuery.SelectedBedroomNo,
                    SelectedPropertyType = developmentsQuery.SelectedPropertyType,
                    SelectedPrice = developmentsQuery.SelectedPrice,
                    IsReleaseToInternet = true,
                    Count = true
                };

                _propertiesSearchService.SearchProperties(query, out var itemCount);

                var hasSearchFilters = !string.IsNullOrWhiteSpace(developmentsQuery.SelectedBedroomNo) ||
                                       !string.IsNullOrWhiteSpace(developmentsQuery.SelectedPropertyType) ||
                                       !string.IsNullOrWhiteSpace(developmentsQuery.SelectedPrice);

                if (itemCount <= 0 && hasSearchFilters)
                {
                    continue;
                }

                filteredDevelopments.Add(new DevelopmentsSearchPageItem
                {
                    DevelopmentId = development.Document.DevelopmentId,
                    DevelopmentCoordinates = new DevelopmentCoordinates
                    {
                        Latitude = development.Document.DevelopmentLatitude,
                        Longitude = development.Document.DevelopmentLongitude
                    },
                    DevelopmentNoOfProperties = itemCount
                });
            }

            return filteredDevelopments;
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