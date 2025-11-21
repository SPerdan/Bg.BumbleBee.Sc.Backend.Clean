using BG.Feature.NewsAndInsights.Models;
using Sitecore.Data.Items;
using System.Collections.Generic;

namespace BG.Feature.NewsAndInsights.Services
{
    public interface INewsService
    {
        string GetDevelopmentNews(Item developmentPage);
        IEnumerable<RelatedLatestNewsItem> GetRelatedLatestNews();
    }
}