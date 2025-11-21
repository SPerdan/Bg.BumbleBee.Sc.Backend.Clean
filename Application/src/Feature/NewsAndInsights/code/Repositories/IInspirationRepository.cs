using BG.Feature.NewsAndInsights.Models;

namespace BG.Feature.NewsAndInsights.Repositories
{
    public interface IInspirationRepository
    {
        NewsItem GetInspirationItem(INewsSearchResultItem result);
    }
}
