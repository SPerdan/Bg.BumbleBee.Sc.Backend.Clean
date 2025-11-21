using BG.Feature.NewsAndInsights.Models;

namespace BG.Feature.NewsAndInsights.Services
{
    public interface INewsSearchService
    {
        NewsResults SearchNews(INewsQuery query);

        NewsResults SearchRelatedLatestNews(INewsQuery query);

        string GetDefaultSelectedNews(string path);

        Filters GetAllFilters();
    }
}