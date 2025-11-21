using BG.Feature.NewsAndInsights.Models;
using Sitecore.Data;
using Sitecore.Data.Items;
using System.Collections.Generic;

namespace BG.Feature.NewsAndInsights.Repositories
{
    public interface INewsRepository
    {
        NewsItem GetNewsItem(INewsSearchResultItem newsResult);

        NewsFilter GetNewsFilter(ID filterId);

        Filters GetAllNewsFilters();

        List<NewsFilter> GetFilters(string settingName, ID fieldId);

        List<NewsFilter> GetNonCorporateFilter(List<NewsFilter> categoriesList);

        bool IsBrand(ID selectedItem);

        string GetSelectedNews(string path);

        string GetSelectedNews(Item pageItem);

        RssNewsFeed GetRssNewsFeed();

        RelatedLatestNews GetCurrentNewsItemData();
    }
}