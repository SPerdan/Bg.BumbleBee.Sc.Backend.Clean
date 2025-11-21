using BG.Feature.NewsAndInsights.Models;
using BG.Feature.NewsAndInsights.Repositories;
using BG.Foundation.AzureSearch.Models.AzureSearch;
using BG.Foundation.AzureSearch.Services.AzureSearch;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.Utilities.Extensions;
using Sitecore;
using Sitecore.ContentSearch;
using Sitecore.ContentSearch.Linq;
using Sitecore.Data.Items;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel.Syndication;
using System.Text;
using System.Web;
using System.Web.Mvc;
using System.Xml;

namespace BG.Feature.NewsAndInsights.Services
{
    public class RssNewsFeedService : IRssNewsFeedService
    {
        private SearchIndexResolver SearchIndexResolver { get; }
        private SearchService<NewsSearchResultItem> SearchService { get; }

        private readonly INewsRepository _newsRepository;

        public RssNewsFeedService(INewsRepository newsRepository)
        {
            _newsRepository = newsRepository;

            SearchIndexResolver = DependencyResolver.Current.GetService<SearchIndexResolver>();
            SearchService = new SearchService<NewsSearchResultItem>(GetSettings());
        }

        public SyndicationFeed GenerateRssNewsXmlFeed()
        {
            var rssNewsFeed = _newsRepository.GetRssNewsFeed();

            if (rssNewsFeed == null || string.IsNullOrWhiteSpace(rssNewsFeed.Source))
            {
                return null;
            }

            var source = Context.Database.GetItem(rssNewsFeed.Source);
            rssNewsFeed.FeedItems = GetRssNewsFeeds(source);

            return CreateXmlDocument(rssNewsFeed);
        }

        private IEnumerable<RssNewsFeedItem> GetRssNewsFeeds(Item sourceItem = null)
        {
            using (var context = GetSearchContext(SearchService.ContextItem))
            {
                var queryable = CreateAndInitializeQuery(context);

                if (sourceItem != null)
                {
                    queryable = queryable.Where(x => x.Paths.Contains(sourceItem.ID));
                }

                queryable = queryable.OrderByDescending(t => t.UpdatedDate);
                var results = queryable.GetResults();

                if (results != null && results.Hits.Any())
                {
                    return PopulateResults(results);
                }

                return new List<RssNewsFeedItem>();
            }
        }

        public string GetXmlData(SyndicationFeed feed)
        {
            var context = HttpContext.Current;
            context.Response.ContentEncoding = Encoding.UTF8;

            var feedFormatter = new Rss20FeedFormatter(feed);
            var xmlWriterSettings = new XmlWriterSettings
            {
                Encoding = Encoding.UTF8
            };

            if (HttpContext.Current.IsDebuggingEnabled)
            {
                // Indent the XML for easier viewing but only in Debug mode. In Release mode, everything is output on 
                // one line for best performance.
                xmlWriterSettings.Indent = true;
            }

            var response = context.Response;
            response.ContentType = Constants.RssFeedSettings.RssFeedContentType;

            using (var stringWriter = new Utf8StringWriter())
            {
                using (var xmlWriter = XmlWriter.Create(stringWriter, xmlWriterSettings))
                {
                    feedFormatter.WriteTo(xmlWriter);
                    xmlWriter.Close();
                }

                return stringWriter.ToString();
            }
        }

        protected virtual IProviderSearchContext GetSearchContext(SitecoreIndexableItem item)
        {
            return SearchIndexResolver.GetIndex(item).CreateSearchContext();
        }

        private IQueryable<NewsSearchResultItem> CreateAndInitializeQuery(IProviderSearchContext context)
        {
            return SearchService.CreateAndInitializeQuery(context);
        }

        private static SearchSettingsBase GetSettings()
        {
            return new SearchSettingsBase
            {
                Root = ItemExtensions.GetItemByPath(Sitecore.Configuration.Settings.GetSetting(Constants.SettingsItems.NewsRootPath)),
                Templates = new[] { Templates.NewsArticle.ID }
            };
        }

        private static IEnumerable<RssNewsFeedItem> PopulateResults(SearchResults<NewsSearchResultItem> results)
        {
            var rssFeeds = new List<RssNewsFeedItem>();
            char[] imageSplitter = { Constants.RssFeedSettings.ImageSplitter };

            var hits = results.Hits;

            var domainUrl = ItemExtensions.GetDomainUrlFromRoot();
            if (string.IsNullOrWhiteSpace(domainUrl))
            {
                domainUrl = string.Empty;
            }

            foreach (var result in hits)
            {
                var imageDetails = new string[] { };
                if (!string.IsNullOrWhiteSpace(result.Document.NewsImageDetails))
                {
                    imageDetails = result.Document.NewsImageDetails.Split(imageSplitter);
                }

                var dateTimeStruct = DateUtil.ToServerTime(result.Document.UpdatedDate);

                var rssFeed = new RssNewsFeedItem
                {
                    Title = !string.IsNullOrWhiteSpace(result.Document.NewsTitle) ? result.Document.NewsTitle : string.Empty,
                    Description = !string.IsNullOrWhiteSpace(result.Document.NewsDescription) ? result.Document.NewsDescription : string.Empty,
                    ImageUrl = !string.IsNullOrWhiteSpace(result.Document.NewsImageDetails) ? domainUrl + imageDetails[0] : string.Empty,
                    ImageType = !string.IsNullOrWhiteSpace(result.Document.NewsImageDetails) ? imageDetails[1] : string.Empty,
                    ImageSize = !string.IsNullOrWhiteSpace(result.Document.NewsImageDetails) ? imageDetails[2] : string.Empty,
                    PubDate = dateTimeStruct.ToUniversalTime().ToString(Constants.RssFeedSettings.DateFormat),
                    Link = domainUrl + result.Document.NewsArticleUrl.Replace(Constants.RssFeedSettings.WhiteSpaceCharacter, Constants.RssFeedSettings.DashCharacter)
                };

                rssFeeds.Add(rssFeed);
            }

            return rssFeeds;
        }

        private SyndicationFeed CreateXmlDocument(RssNewsFeed rssNewsFeed)
        {
            var feed = new SyndicationFeed(Constants.RssFeedSettings.FeedTitle, Constants.RssFeedSettings.FeedDescription, new Uri(rssNewsFeed.Link))
            {
                Title = new TextSyndicationContent(rssNewsFeed.Title, TextSyndicationContentKind.Html),
                Description = new TextSyndicationContent(rssNewsFeed.Description, TextSyndicationContentKind.Html)
            };

            var doc = new XmlDocument();

            var items = new List<SyndicationItem>();

            foreach (var feedItem in rssNewsFeed.FeedItems)
            {
                var item = new SyndicationItem(feedItem.Title, feedItem.Description, new Uri(feedItem.Link));

                var pubDate = doc.CreateElement(Constants.RssFeedSettings.PubDateXmlElement);
                pubDate.InnerText = feedItem.PubDate;
                item.ElementExtensions.Add(pubDate);

                var imageDetails = doc.CreateElement(Constants.RssFeedSettings.EnclosureXmlElement);
                imageDetails.SetAttribute(Constants.RssFeedSettings.UrlXmlAttribute, feedItem.ImageUrl);
                imageDetails.SetAttribute(Constants.RssFeedSettings.LengthXmlAttribute, feedItem.ImageSize);
                imageDetails.SetAttribute(Constants.RssFeedSettings.TypeXmlAttribute, feedItem.ImageType);
                item.ElementExtensions.Add(imageDetails);

                items.Add(item);
            }

            feed.Items = items;
            feed.Language = rssNewsFeed.Language;

            return feed;
        }
    }
}