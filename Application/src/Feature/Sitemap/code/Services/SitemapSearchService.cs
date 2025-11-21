using BG.Feature.Sitemap.Models;
using BG.Foundation.AzureSearch.Models.AzureSearch;
using BG.Foundation.AzureSearch.Services.AzureSearch;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using Sitecore.ContentSearch;
using Sitecore.ContentSearch.Linq;
using Sitecore.Data.Items;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace BG.Feature.Sitemap.Services
{
    public class SitemapSearchService : ISitemapSearchService
    {
        private SearchIndexResolver SearchIndexResolver { get; }
        private SearchService<SitemapSearchResultItem> SearchService { get; }

        public SitemapSearchService()
        {
            SearchIndexResolver = DependencyResolver.Current.GetService<SearchIndexResolver>();
            SearchService = new SearchService<SitemapSearchResultItem>(GetSettings());
        }

        public IEnumerable<SitemapResult> SearchSitemapItems(Item sourceItem = null)
        {
            using (var context = GetSearchContext(SearchService.ContextItem))
            {
                var queryable = CreateAndInitializeQuery(context);

                if (sourceItem != null)
                {
                    queryable = queryable.Where(x => x.Paths.Contains(sourceItem.ID));
                }

                queryable = FilterOnExclude(queryable);

                var results = queryable.GetResults();

                if (results != null && results.Hits.Any())
                {
                    return PopulateResults(results);
                }

                return new List<SitemapResult>();
            }
        }

        private static IEnumerable<SitemapResult> PopulateResults(SearchResults<SitemapSearchResultItem> results)
        {
            var sitemapItems = new List<SitemapResult>();
            var hits = results.Hits;

            foreach (var hit in hits)
            {
                var sitemapItem = new SitemapResult
                {
                    ItemUrl = !string.IsNullOrWhiteSpace(hit.Document.ItemUrl) ? hit.Document.ItemUrl : string.Empty,
                    ChangeFreq = !string.IsNullOrWhiteSpace(hit.Document.ChangeFreq) ? hit.Document.ChangeFreq : string.Empty,
                    LastModified = hit.Document.LastModified.ToLocalTime().ToString("yyyy-MM-ddTHH:mm:ssK"),
                    Priority = !string.IsNullOrWhiteSpace(hit.Document.ChangeFreq) ? hit.Document.Priority : string.Empty
                };

                sitemapItems.Add(sitemapItem);
            }

            return sitemapItems;
        }

        protected virtual IProviderSearchContext GetSearchContext(SitecoreIndexableItem item)
        {
            return SearchIndexResolver.GetIndex(item).CreateSearchContext();
        }

        private IQueryable<SitemapSearchResultItem> CreateAndInitializeQuery(IProviderSearchContext context)
        {
            return SearchService.CreateAndInitializeQuery(context);
        }

        private static IQueryable<SitemapSearchResultItem> FilterOnExclude(IQueryable<SitemapSearchResultItem> queryable)
        {
            return queryable.Where(i => i.IncludeInSearchResultsAndSitemap);
        }

        private static SearchSettingsBase GetSettings()
        {
            return new SearchSettingsBase
            {
                Root = ItemExtensions.GetItemByPath(Sitecore.Configuration.Settings.GetSetting(Constants.SettingsItems.SitemapRootPath)),
                Templates = new[]
                {
                    Templates.HomePage.ID,
                    Foundation.BaseTemplates.Templates.BgWebsite.MainPage.ID,
                    Foundation.BaseTemplates.Templates.BgWebsite.Page.ID,
                    Foundation.BumbleBeeScSettings.Templates.NewsAndInsights.ID,
                    Foundation.BumbleBeeScSettings.Templates.CommercialUnitPage.ID,
                    Templates.NewsLandingPage.ID,
                    Templates.NewsArticles.ID,
                    Templates.OtherDevelopmentsProjects.ID,
                    Templates.DevelopmentCityPage.ID,
                    Templates.DevelopmentAreaPage.ID,
                    Templates.DevelopmentPage.ID,
                    Templates.PhasePage.ID,
                    Templates.BerkeleyInspirationArticles.ID
                }
            };
        }
    }
}