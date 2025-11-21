using BG.Feature.NewsAndInsights.Models;
using BG.Feature.NewsAndInsights.Repositories;
using BG.Foundation.AzureSearch.Models.AzureSearch;
using BG.Foundation.AzureSearch.Services.AzureSearch;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.Dictionary.Helpers;
using Sitecore.ContentSearch;
using Sitecore.ContentSearch.Linq;
using Sitecore.Data;
using System;
using System.Linq;
using System.Web.Mvc;

namespace BG.Feature.NewsAndInsights.Services
{
    public class DevelopmentNewsSearchService : IDevelopmentNewsSearchService
    {
        private SearchService<DevelopmentSearchResultItem> SearchService { get; }
        private SearchIndexResolver SearchIndexResolver { get; }

        private readonly INewsRepository _newsRepository;
        private readonly IInspirationRepository _inspirationRepository;
        private readonly IBlogRepository _blogRepository;
        private readonly IDictionaryExtensions _dictionaryExtensions;

        public DevelopmentNewsSearchService(INewsRepository newsRepository, IDictionaryExtensions dictionaryExtensions, IInspirationRepository inspirationRepository, IBlogRepository blogRepository)
        {
            SearchIndexResolver = DependencyResolver.Current.GetService<SearchIndexResolver>();
            SearchService = new SearchService<DevelopmentSearchResultItem>(GetSettings());

            _newsRepository = newsRepository;
            _inspirationRepository = inspirationRepository;
            _blogRepository = blogRepository;

            _dictionaryExtensions = dictionaryExtensions;
        }

        public NewsResults SearchDevelopmentNews(INewsQuery query)
        {
            using (var context = GetSearchContext(SearchService.ContextItem))
            {
                var queryable = CreateAndInitializeQuery(context);

                var newsResults = new NewsResults();

                queryable = FilterOnDevelopments(queryable, query);
                queryable = OrderByDate(queryable);

                var results = queryable.GetResults();

                if (results != null && results.Hits.Any())
                {
                    newsResults = PopulateDevelopmentNewsResults(results);
                    foreach (var hit in results.Hits)
                    {
                        var doc = hit.Document;
                        Foundation.Common.Helpers.DeveloperLogHelper.Log($"{doc.NewsId} {doc.TemplateName} {doc.Version} {doc.IsLatestVersion} {doc.Path}");
                    }
                }

                return newsResults;
            }
        }

        private NewsResults PopulateDevelopmentNewsResults(SearchResults<DevelopmentSearchResultItem> results)
        {
            var newsResults = new NewsResults
            {
                TotalNoOfItems = results.TotalSearchResults,
                NewsItems = results.Hits
                .Select(i => GetDevelopmentSearchResultItem(i.Document))
                .Where(i => i != null)
                .Take(3)
            };
            return newsResults;
        }


        private NewsItem GetDevelopmentSearchResultItem(DevelopmentSearchResultItem articleSearchResultItem)
        {
            if (articleSearchResultItem.TemplateId == Templates.InspirationArticle.ID)
            {
                return _inspirationRepository.GetInspirationItem(articleSearchResultItem);
            }
            else if (articleSearchResultItem.TemplateId == Templates.NewsArticle.ID)
            {
                return _newsRepository.GetNewsItem(articleSearchResultItem);
            }
            else if (articleSearchResultItem.TemplateId == Templates.BlogPage.ID)
            {
                return _blogRepository.GetBlogItem(articleSearchResultItem);
            }
            return null;
        }

        private IQueryable<DevelopmentSearchResultItem> FilterOnDevelopments(IQueryable<DevelopmentSearchResultItem> queryable, INewsQuery query)
        {
            if (!ID.TryParse(query.SelectedNews, out var developmentId))
            {
                return queryable;
            }

            return queryable.Where(i => i.Developments.Contains(developmentId)
                                       || (!ID.IsNullOrEmpty(query.InspirationDevelopment) && i.InspirationDevelopments != null && i.InspirationDevelopments.Contains(query.InspirationDevelopment))
                                       || (i.IsBlog && query.CurrentDevelopmentId == i.Parent && !string.IsNullOrEmpty(i.BlogImage)));
        }

        private static IQueryable<DevelopmentSearchResultItem> OrderByDate(IQueryable<DevelopmentSearchResultItem> queryable)
        {
            queryable = queryable.OrderByDescending(item => item.IsPinned).ThenByDescending(item => item.UpdatedDate);
            return queryable;
        }

        private IQueryable<DevelopmentSearchResultItem> CreateAndInitializeQuery(IProviderSearchContext context)
        {
            return SearchService.CreateAndInitializeQuery(context);
        }

        protected virtual IProviderSearchContext GetSearchContext(SitecoreIndexableItem item)
        {
            return SearchIndexResolver.GetIndex(item).CreateSearchContext();
        }

        private ISearchSettings GetSettings()
        {
            return new SearchSettingsBase
            {
                Root = ItemExtensions.GetItemByPath(Sitecore.Configuration.Settings.GetSetting(Constants.SettingsItems.NewsRootPath)),
                Templates = new[] { Templates.NewsArticle.ID, Templates.InspirationArticle.ID, Templates.BlogPage.ID }
            };
        }
    }
}