using BG.Feature.NewsAndInsights.Models;
using BG.Feature.NewsAndInsights.Repositories;
using Sitecore.Data.Items;
using System.Collections.Generic;
using System.Linq;

namespace BG.Feature.NewsAndInsights.Services
{
    public class NewsService : INewsService
    {
        private readonly INewsRepository _newsRepository;
        private readonly INewsSearchService _newsSearchService;

        public NewsService(INewsRepository newsRepository, INewsSearchService newsSearchService)
        {
            _newsRepository = newsRepository;
            _newsSearchService = newsSearchService;
        }

        public string GetDevelopmentNews(Item developmentPage)
        {
            return _newsRepository.GetSelectedNews(developmentPage);
        }

        public IEnumerable<RelatedLatestNewsItem> GetRelatedLatestNews()
        {
            var newsList = GetNewsItems();

            var relatedLatestNewsList = new List<RelatedLatestNewsItem>();

            if (newsList.Count == 0)
            {
                return relatedLatestNewsList;
            }

            foreach (var newsItem in newsList)
            {
                relatedLatestNewsList.Add(new RelatedLatestNewsItem()
                {
                    Title = newsItem.Title,
                    ShortDescription = newsItem.Description,
                    Date = newsItem.Date,
                    LinkHref = newsItem.LinkHref
                });
            }

            return relatedLatestNewsList;
        }

        private IList<NewsItem> GetNewsItems()
        {
            var currentItemData = _newsRepository.GetCurrentNewsItemData();

            const int noOfResultsMax = Constants.RelatedLatestNews.MaxItems;

            return currentItemData.SelectedCategories.Count >= Constants.RelatedLatestNews.MinCategories
                ? GetCorporateNewsItems(noOfResultsMax, currentItemData).ToList()
                : GetNonCorporateNewsItems(noOfResultsMax, currentItemData).ToList();
        }

        private IEnumerable<NewsItem> GetCorporateNewsItems(int noOfResultsMax, RelatedLatestNews currentItemData)
        {
            var newsList = new List<NewsItem>();

            var firstResults = _newsSearchService.SearchRelatedLatestNews(new NewsQuery
            {
                NoOfResults = noOfResultsMax,
                CurrentItemHasCategories = true,
                CurrentNewsId = currentItemData.CurrentNewsId,
                CurrentItemSelectedCategories = currentItemData.SelectedCategories
            });

            if (firstResults?.NewsItems != null)
            {
                newsList.AddRange(firstResults.NewsItems);
            }

            if (firstResults?.TotalNoOfItems < noOfResultsMax)
            {
                var secondResults = _newsSearchService.SearchRelatedLatestNews(new NewsQuery
                {
                    NoOfResults = noOfResultsMax - firstResults.TotalNoOfItems,
                    CurrentItemHasCategories = true,
                    CurrentNewsId = currentItemData.CurrentNewsId,
                    CurrentItemSelectedDevelopments = currentItemData.SelectedDevelopments,
                    CurrentItemSelectedBrands = currentItemData.SelectedBrands,
                    AlreadySearchedNews = newsList.Select(x => x.Id)
                });

                if (secondResults.NewsItems != null)
                {
                    newsList.AddRange(secondResults.NewsItems);
                }
            }

            return newsList;
        }

        private IEnumerable<NewsItem> GetNonCorporateNewsItems(int noOfResultsMax, RelatedLatestNews currentItemData)
        {
            var newsList = new List<NewsItem>();

            var firstResults = _newsSearchService.SearchRelatedLatestNews(new NewsQuery
            {
                NoOfResults = noOfResultsMax,
                CurrentItemHasCategories = false,
                CurrentNewsId = currentItemData.CurrentNewsId,
                CurrentItemSelectedDevelopments = currentItemData.SelectedDevelopments
            });

            if (firstResults.NewsItems != null)
            {
                newsList.AddRange(firstResults.NewsItems);
            }

            if (firstResults.TotalNoOfItems < noOfResultsMax)
            {
                var secondResults = _newsSearchService.SearchRelatedLatestNews(new NewsQuery
                {
                    NoOfResults = noOfResultsMax - firstResults.TotalNoOfItems,
                    CurrentItemHasCategories = false,
                    CurrentNewsId = currentItemData.CurrentNewsId,
                    CurrentItemSelectedBrands = currentItemData.SelectedBrands,
                    AlreadySearchedNews = newsList.Select(x => x.Id)
                });

                if (secondResults.NewsItems != null)
                {
                    newsList.AddRange(secondResults.NewsItems);
                }
            }

            return newsList;
        }

    }
}