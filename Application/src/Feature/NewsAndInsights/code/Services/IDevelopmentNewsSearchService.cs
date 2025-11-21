using BG.Feature.NewsAndInsights.Models;

namespace BG.Feature.NewsAndInsights.Services
{
    public interface IDevelopmentNewsSearchService
    {
        NewsResults SearchDevelopmentNews(INewsQuery query);
    }
}
