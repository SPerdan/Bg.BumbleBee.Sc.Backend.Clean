using BG.Feature.Metadata;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using System.Collections.Generic;
using System.IO;
using System.Web;

namespace BG.Feature.Awards.Tests.Helpers
{
    public static class MetadataHelper
    {
        public static void SetHttpContextForDevelopment()
        {
            var developmentId = ID.NewID;
            var queryString = "developmentid=" + developmentId;
            SetHttpContext(queryString);
        }

        public static void MockTwitterCard(Db db, string twitterCardId, string twitterCardValue)
        {
            var dbDevItem = new DbItem("TwitterCard", new ID(twitterCardId));
            dbDevItem.Fields.Add(
                new DbField("Value")
                {
                    Value = twitterCardValue
                }
            );
            db.Add(dbDevItem);
        }

        public static void MockDevelopment(Db db, Dictionary<ID, string> keyValuePairs, string cannonicalLink, string ogUrl)
        {
            var developmentId = ID.NewID;
            var dbDevItem = new DbItem("Development", developmentId, Templates.Pages.DevelopmentPage.ID);

            foreach (KeyValuePair<ID, string> entry in keyValuePairs)
            {
                dbDevItem.Fields.Add(new DbField(entry.Key)
                {
                    Value = entry.Value
                });
            }

            dbDevItem.Fields.Add(new DbLinkField("CannonicalLink", Templates.Metadata.Fields.OgUrl)
            {
                Url = ogUrl,
                LinkType = "external"
            });

            dbDevItem.Fields.Add(new DbLinkField("CannonicalLink", Templates.Metadata.Fields.CanonicalUrl)
            {
                Url = cannonicalLink,
                LinkType = "external"
            });

            dbDevItem.Fields.Add(new DbField("OgImage", Templates.Metadata.Fields.OgImage)
            {
                Type = "ImageField",
                Value = "https://cdn.berkeleygroup.co.uk"
            });

            db.Add(dbDevItem);
            Sitecore.Context.Item = db.GetItem(dbDevItem.ID);
        }

        public static FakeSiteContext GetSiteContext()
        {
            // Arrange
            return new FakeSiteContext(new Sitecore.Collections.StringDictionary()
            {
                ["database"] = "master",
                ["rootPath"] = "/sitecore/content",
                ["enableWebEdit"] = "false"
            });
        }

        private static void SetHttpContext(string queryString)
        {
            HttpContext.Current = new HttpContext(
                new HttpRequest("", "http://tempuri.org", queryString)
                {
                    Browser = new HttpBrowserCapabilities
                    {
                        Capabilities = new Dictionary<string, string> { ["browser"] = "chrome" }
                    }
                },
                new HttpResponse(new StringWriter())
            );
        }
    }
}
