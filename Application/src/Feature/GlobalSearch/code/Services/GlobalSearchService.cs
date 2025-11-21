using BG.Feature.GlobalSearch.Models;
using BG.Foundation.AzureSearch.Models.AzureSearch;
using BG.Foundation.AzureSearch.Services.AzureSearch;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.Dictionary.Helpers;
using BG.Foundation.Utilities.Utils;
using Sitecore.ContentSearch;
using Sitecore.ContentSearch.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace BG.Feature.GlobalSearch.Services
{
    public class GlobalSearchService : IGlobalSearchService
    {
        private readonly IDictionaryExtensions _dictionaryExtensions;
        private SearchIndexResolver SearchIndexResolver { get; }
        internal static IRequestParser RestrictionsBasedIp { get; set; } = new RequestParser();

        private SearchService<GlobalSearchResultItem> SearchService { get; }

        public GlobalSearchService(IDictionaryExtensions dictionaryExtensions)
        {
            _dictionaryExtensions = dictionaryExtensions;

            SearchIndexResolver = DependencyResolver.Current.GetService<SearchIndexResolver>();
            SearchService = new SearchService<GlobalSearchResultItem>(GetSettings());
        }

        public GlobalSearchResults SearchGlobalItems(IGlobalSearchQuery query)
        {
            using (var context = GetSearchContext(SearchService.ContextItem))
            {
                var queryable = CreateAndInitializeQuery(context);

                queryable = FilterOnText(queryable, query);
                queryable = FilterOnExclude(queryable);

                queryable = SearchService.AddPaging(queryable, query, Constants.SettingsItems.DefaultItemsPerPage);

                var results = queryable.GetResults();

                if (results != null && results.Hits.Any())
                {
                    return PopulateResults(results);
                }

                return null;
            }
        }

        protected virtual IProviderSearchContext GetSearchContext(SitecoreIndexableItem item)
        {
            return SearchIndexResolver.GetIndex(item).CreateSearchContext();
        }

        private IQueryable<GlobalSearchResultItem> CreateAndInitializeQuery(IProviderSearchContext context)
        {
            return SearchService.CreateAndInitializeQuery(context);
        }

        private static IQueryable<GlobalSearchResultItem> FilterOnExclude(IQueryable<GlobalSearchResultItem> queryable)
        {
            return queryable.Where(i => i.IncludeInSearchResultsAndSitemap);
        }

        private static IQueryable<GlobalSearchResultItem> FilterOnText(IQueryable<GlobalSearchResultItem> queryable, IGlobalSearchQuery query)
        {
            return queryable.Where(i => i.PageTitle.Equals(query.QueryText) || i.ShortDescription.Equals(query.QueryText) || i.Description.Equals(query.QueryText) || i.GlobalSearchText.Equals(query.QueryText));
        }

        private GlobalSearchResults PopulateResults(SearchResults<GlobalSearchResultItem> results)
        {
            var globalSearchResults = new GlobalSearchResults
            {
                TotalNumberResults = results.TotalSearchResults,
                GlobalSearchItems = new List<GlobalSearchItem>()
            };

            var hits = results.Hits;
            var relevanceDictionaryKey = _dictionaryExtensions.Dictionary("/Relevance", "Relevance");

            foreach (var result in hits)
            {
                var relevance = SetRelevance(result.Score);

                var globalSearchItem = new GlobalSearchItem
                {
                    Title = result.Document.PageTitle,
                    ShortDescription = result.Document.ShortDescription,
                    ItemUrl = result.Document.ItemUrl.Replace(" ", "-"),
                    RelevanceValue = relevance,
                    RelevanceText = relevanceDictionaryKey + " " + relevance
                };

                globalSearchResults.GlobalSearchItems.Add(globalSearchItem);
            }

            return globalSearchResults;
        }

        private static SearchSettingsBase GetSettings()
        {
            return new SearchSettingsBase
            {
                Root = ItemExtensions.GetItemByPath(Sitecore.Configuration.Settings.GetSetting(Constants.SettingsItems.GlobalSearchRootPath)),
                Templates = new[]
                {
                    Templates.HomePage.ID,
                    Foundation.BaseTemplates.Templates.BgWebsite.MainPage.ID,
                    Foundation.BaseTemplates.Templates.BgWebsite.Page.ID,
                    Foundation.BumbleBeeScSettings.Templates.NewsAndInsights.ID,
                    Templates.NewsLandingPage.ID,
                    Templates.NewsArticles.ID,
                    Templates.OtherDevelopmentsProjects.ID,
                    Templates.DevelopmentCityPage.ID,
                    Templates.DevelopmentAreaPage.ID,
                    Templates.DevelopmentPage.ID,
                    Templates.PhasePage.ID
                }
            };
        }

        private static string SetRelevance(float score)
        {
            double percentVal;

            if (score >= 1)
            {
                percentVal = 100;
            }
            else
            {
                percentVal = Math.Round((score / 1) * 100);
            }

            return percentVal + "%";
        }
    }
}