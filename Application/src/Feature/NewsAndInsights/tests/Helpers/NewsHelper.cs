using BG.Feature.NewsAndInsights.Models;
using Sitecore.Collections;
using Sitecore.ContentSearch.Linq;
using Sitecore.Data;
using Sitecore.Data.Items;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using System;
using System.Collections.Generic;
using System.ServiceModel.Syndication;
using System.Xml;

namespace BG.Feature.NewsAndInsights.Tests.Helpers
{
    public static class NewsHelper
    {
        public static DbItem GetRssFeedItem(DbItem dbReferencedItem)
        {
            var dbItem = new DbItem("Item", ID.NewID)
            {
                new DbField("Source", Templates.RssNewsFeedPage.Fields.Source)
                {
                    Value = "/sitecore/content/News"
                },
                new DbField("Title", Templates.RssNewsFeedPage.Fields.Title)
                {
                    Value = "Berkeley Group"
                },
                new DbField("Description", Templates.RssNewsFeedPage.Fields.Description)
                {
                    Value = "News from the Berkeley Group Berkeley Group"
                },
                new DbLinkField("Link", Templates.RssNewsFeedPage.Fields.Link)
                {
                    LinkType = "internal",
                    TargetID = dbReferencedItem.ID
                }
            };

            return dbItem;
        }

        public static RssNewsFeed PopulateRssNewsFeed(Item rssItem)
        {
            return new RssNewsFeed
            {
                Title = rssItem.Fields[Templates.RssNewsFeedPage.Fields.Title].Value,
                Description = rssItem.Fields[Templates.RssNewsFeedPage.Fields.Description].Value,
                Source = rssItem.Fields[Templates.RssNewsFeedPage.Fields.Source].Value,
                Language = "en",
                Link = "http://dev.berkeley.local",
                FeedItems = new List<RssNewsFeedItem>
                {
                    new RssNewsFeedItem
                    {
                        Description = "test",
                        ImageSize = "121212",
                        ImageType = "image/png",
                        ImageUrl = "http://dev.berkeley.local/image.png",
                        Link = "http://dev.berkeley.local",
                        PubDate = "Fri, 06 Mar 2020 13:03:53 GMT",
                        Title = "Berkeley Group"
                    },
                    new RssNewsFeedItem
                    {
                        Description = "test2",
                        ImageSize = "43534543",
                        ImageType = "image/png",
                        ImageUrl = "http://dev.berkeley.local/image2.png",
                        Link = "http://dev.berkeley.local",
                        PubDate = "Fri, 06 Mar 2020 13:03:53 GMT",
                        Title = "Berkeley Group2"
                    }
                }
            };
        }

        public static SyndicationFeed CreateFeedItem(Item rssFeed)
        {
            var rssNewsFeed = PopulateRssNewsFeed(rssFeed);

            var feed = new SyndicationFeed("Feed Title", "Feed Description", new Uri(rssNewsFeed.Link));

            feed.Title = new TextSyndicationContent(rssNewsFeed.Title, TextSyndicationContentKind.Html);
            feed.Description = new TextSyndicationContent(rssNewsFeed.Description, TextSyndicationContentKind.Html);

            var doc = new XmlDocument();

            var items = new List<SyndicationItem>();

            foreach (var feedItem in rssNewsFeed.FeedItems)
            {
                var item = new SyndicationItem(feedItem.Title, feedItem.Description, new Uri(feedItem.Link));

                var pubDate = doc.CreateElement("pubDate");
                pubDate.InnerText = feedItem.PubDate;

                items.Add(item);
            }

            feed.Items = items;

            feed.Language = rssNewsFeed.Language;

            return feed;
        }

        public static DbItem SetAllFilters()
        {
            var dbItem = new DbItem("AllFilters", ID.NewID)
                        {
                            new DbItem("AllBrands", ID.NewID, Templates.AllNewsFilters.ID)
                            {
                                new DbField("Text", Templates.AllNewsFilters.Fields.Text)
                                {
                                    Value = "All Brands"
                                },
                                new DbField("FilterValue", Templates.AllNewsFilters.Fields.FilterValue)
                                {
                                    Value = "1"
                                }
                            },
                            new DbItem("AllCategories", ID.NewID, Templates.AllNewsFilters.ID)
                            {
                                new DbField("Text", Templates.AllNewsFilters.Fields.Text)
                                {
                                    Value = "All Categories"
                                },
                                new DbField("FilterValue", Templates.AllNewsFilters.Fields.FilterValue)
                                {
                                    Value = "2"
                                }
                            },
                            new DbItem("AllNews", ID.NewID, Templates.AllNewsFilters.ID)
                            {
                                new DbField("Text", Templates.AllNewsFilters.Fields.Text)
                                {
                                    Value = "All News"
                                },
                                new DbField("FilterValue", Templates.AllNewsFilters.Fields.FilterValue)
                                {
                                    Value = "0"
                                }
                            },
                            new DbItem("AllTypes", ID.NewID, Templates.AllNewsFilters.ID)
                            {
                                new DbField("Text", Templates.AllNewsFilters.Fields.Text)
                                {
                                    Value = "All Types"
                                },
                                new DbField("FilterValue", Templates.AllNewsFilters.Fields.FilterValue)
                                {
                                    Value = "3"
                                }
                            },
                            new DbItem("NonCorporate", ID.NewID, Templates.AllNewsFilters.ID)
                            {
                                new DbField("Text", Templates.AllNewsFilters.Fields.Text)
                                {
                                    Value = "Non-Corporate"
                                },
                                new DbField("FilterValue", Templates.AllNewsFilters.Fields.FilterValue)
                                {
                                    Value = "4"
                                }
                            }
            };

            return dbItem;
        }

        public static DbItem SetBrandsFilters()
        {
            var dbItem = new DbItem("Brands", ID.NewID)
                        {
                            new DbItem("Berkeley", ID.NewID, Foundation.BaseTemplates.Templates.Brand.ID)
                            {
                                new DbField("Name", Foundation.BaseTemplates.Templates.Brand.Fields.Name)
                                {
                                    Value = "Berkeley"
                                }
                            },
                            new DbItem("St George", ID.NewID, Foundation.BaseTemplates.Templates.Brand.ID)
                            {
                                new DbField("Name", Foundation.BaseTemplates.Templates.Brand.Fields.Name)
                                {
                                    Value = "St George"
                                }
                            },
                            new DbItem("Berkeley Group", ID.NewID, Foundation.BaseTemplates.Templates.Brand.ID)
                            {
                                new DbField("Name", Foundation.BaseTemplates.Templates.Brand.Fields.Name)
                                {
                                    Value = "Berkeley Group"
                                }
                            }
            };

            return dbItem;
        }

        public static DbItem SetDevelopmentsFilters(ID developmentPageId)
        {
            var dbItem = new DbItem("Developments", ID.NewID)
            {
                new DbItem("BatterseaReach", ID.NewID, Templates.DevelopmentsNewsFilter.ID)
                {
                    new DbField("Text", Templates.DevelopmentsNewsFilter.Fields.Text)
                    {
                        Value = "Battersea Reach"
                    },
                    new DbField("Development", Templates.DevelopmentsNewsFilter.Fields.Development)
                    {
                        Value = developmentPageId.ToString()
                    }
                },
                new DbItem("Broadacres", ID.NewID, Templates.DevelopmentsNewsFilter.ID)
                {
                    new DbField("Text", Templates.DevelopmentsNewsFilter.Fields.Text)
                    {
                        Value = "Broadacres"
                    },
                    new DbField("Development", Templates.DevelopmentsNewsFilter.Fields.Development)
                    {
                        Value = ID.Null.ToString()
                    }
                }
            };

            return dbItem;
        }

        public static DbItem SetBrandOrDevelopmentPage(ID templateId, string fieldValue)
        {
            var dbItem = new DbItem("Home", ID.NewID)
            {
                new DbItem("page", ID.NewID, templateId)
                {
                    new DbField("Page Title", Templates.CommonFields.Fields.PageTitle)
                    {
                        Value = fieldValue
                    }
                }
            };

            return dbItem;
        }

        public static FacetResults SetFacets()
        {
            return new FacetResults
            {
                Categories =
                {
                    new FacetCategory(Constants.FilterCategories.Brands,
                        new List<FacetValue>
                        {
                            new FacetValue("{97E2CCD0-9C66-4A60-8DC3-679FF60DC5D2}", 2)
                        }),
                    new FacetCategory(Constants.FilterCategories.Developments,
                        new List<FacetValue>
                        {
                            new FacetValue("{75447E6A-710D-4859-A0FB-0CE51320DB38}", 3)
                        }),
                    new FacetCategory(Constants.FilterCategories.Categories,
                        new List<FacetValue>
                        {
                            new FacetValue("{F69A2D71-CCEA-4539-B340-186EBAD1718C}", 5)
                        }),
                    new FacetCategory(Constants.FilterCategories.Types,
                        new List<FacetValue>
                        {
                            new FacetValue("{DB2AD7EF-EC4E-4E40-A23E-963B4DCF9229}", 1)
                        })
                }
            };
        }

        public static void SetDictionaryStructure(Db _db)
        {
            var dbStructure =
                new DbItem("BGTenant", new ID())
                {
                    new DbItem("GroupWebsite", new ID())
                    {
                        new DbItem("Home", new ID())
                        {
                            new DbItem("Data", new ID())
                            {
                                new DbItem("Dictionary", new ID())
                            }
                        }
                    }
                };

            _db.Add(dbStructure);
        }

        public static FakeSiteContext SetFakeContext()
        {
            return new FakeSiteContext(new StringDictionary()
            {
                ["rootPath"] = "/sitecore/content",
                ["database"] = "master",
                ["dictionaryPath"] = "/sitecore/content/BGTenant/GroupWebsite/Home/Data/Dictionary"
            });
        }
    }
}
