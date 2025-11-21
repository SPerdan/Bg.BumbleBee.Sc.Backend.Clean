using System.ServiceModel.Syndication;

namespace BG.Feature.NewsAndInsights.Services
{
    public interface IRssNewsFeedService
    {
        SyndicationFeed GenerateRssNewsXmlFeed();

        string GetXmlData(SyndicationFeed feed);
    }
}
