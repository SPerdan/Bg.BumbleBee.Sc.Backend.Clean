using BG.Feature.NewsAndInsights.Models;

namespace BG.Feature.NewsAndInsights.Repositories
{
    public interface IBlogRepository
    {
        NewsItem GetBlogItem(INewsSearchResultItem result);
    }
}
