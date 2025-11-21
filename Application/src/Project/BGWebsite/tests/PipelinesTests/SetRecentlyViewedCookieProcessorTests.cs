using BG.Project.BGWebsite.Pipelines;
using NSubstitute;
using Sitecore;
using Sitecore.Collections;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Pipelines.HttpRequest;
using Sitecore.Sites;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using Xunit;

namespace BG.Project.BGWebsite.Tests.PipelinesTests
{
    public class SetRecentlyViewedCookieProcessorTests : IDisposable
    {
        Db _db { get; }

        private static readonly string LocalUrl = $"{Domain}{RootPath}/{ItemName}";
        private const string Domain = "http://dev.berkeley.local";
        private const string RootPath = "/sitecore/content";
        private const string WebDbName = "web";
        private const string MasterDbName = "master";
        private const string WebsiteName = "BKWebsite";
        private const string ItemName = "Item";

        public SetRecentlyViewedCookieProcessorTests()
        {
            Context.Items.Clear();
            Context.Database = null;
            HttpContext.Current = null;
            _db = new Db(WebDbName);
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                Context.Items.Clear();
                Context.Database = null;
                HttpContext.Current = null;
                _db?.Dispose();
            }
        }

        [Fact]
        public void SetRecentlyViewedCookieProcessor_Context_NotNull()
        {
            var args = GetHttpRequestArgs();

            using (new SiteContextSwitcher(GetFakeContext()))
            {
                var setRecentlyViewedCookieProcessor = new SetRecentlyViewedCookieProcessor();
                setRecentlyViewedCookieProcessor.Process(args);

                Assert.NotNull(args.HttpContext);
                Assert.NotNull(args.HttpContext.Request);
                Assert.NotNull(args.HttpContext.Response);
                Assert.NotNull(Context.Site);
                Assert.NotNull(Context.Site.Name);
                Assert.Equal(Context.Site.Name, Foundation.BumbleBeeScSettings.Constants.SiteData.SiteName);
            }
        }

        [Fact]
        public void SetRecentlyViewedCookieProcessor_Context_IsNull()
        {
            var args = GetHttpRequestArgs();

            var setRecentlyViewedCookieProcessor = new SetRecentlyViewedCookieProcessor();
            setRecentlyViewedCookieProcessor.Process(args);

            Assert.Null(Context.Site);
        }

        [Fact]
        public void SetRecentlyViewedCookieProcessor_Context_Database_IsNull()
        {
            var requestArgs = GetHttpRequestArgs();

            using (new SiteContextSwitcher(GetFakeContext(string.Empty)))
            {
                var setRecentlyViewedCookieProcessor = new SetRecentlyViewedCookieProcessor();
                setRecentlyViewedCookieProcessor.Process(requestArgs);

                Assert.Null(Context.Database);
            }
        }

        [Fact]
        public void SetRecentlyViewedCookieProcessor_Context_Item_IsNull()
        {
            var requestArgs = GetHttpRequestArgs();

            using (new SiteContextSwitcher(GetFakeContext(WebDbName)))
            {
                var setRecentlyViewedCookieProcessor = new SetRecentlyViewedCookieProcessor();
                setRecentlyViewedCookieProcessor.Process(requestArgs);

                Assert.Null(Context.Item);
            }
        }

        [Fact]
        public void SetRecentlyViewedCookieProcessor_Context_Item_NotNull()
        {
            var requestArgs = GetHttpRequestArgs();

            var fakeDevelopmentItem = CreateFakeItem(
                "Development Page",
                "Development 1",
                ID.NewID,
                ID.NewID);

            using (new SiteContextSwitcher(GetFakeContext()))
            {
                var developmentItem = _db.GetItem(fakeDevelopmentItem.FullPath);

                Context.Database = _db.Database;
                Context.Item = developmentItem;

                var setRecentlyViewedCookieProcessor = new SetRecentlyViewedCookieProcessor();
                setRecentlyViewedCookieProcessor.Process(requestArgs);

                Assert.NotNull(Context.Item);
            }
        }

        [Fact]
        public void SetRecentlyViewedCookieProcessor_DevelopmentCookie_IsSet()
        {
            var requestArgs = GetHttpRequestArgs();

            var developmentItemId = ID.NewID;

            requestArgs.HttpContext.Request.Cookies.Add(
                new HttpCookie(
                    Feature.Developments.Constants.Cookies.RecentlyViewedDevelopments,
                    developmentItemId.ToString()));

            var fakeDevelopmentItem = CreateFakeItem(
                "Development",
                "Development 1",
                developmentItemId,
                Feature.Developments.Templates.Pages.DevelopmentPage.ID);

            using (new SiteContextSwitcher(GetFakeContext()))
            {
                var developmentItem = _db.GetItem(fakeDevelopmentItem.FullPath);

                Context.Database = _db.Database;
                Context.Item = developmentItem;

                var setRecentlyViewedCookieProcessor = new SetRecentlyViewedCookieProcessor();
                setRecentlyViewedCookieProcessor.Process(requestArgs);

                var cookieString = requestArgs.HttpContext.Response.Cookies[Feature.Developments.Constants.Cookies.RecentlyViewedDevelopments]?.Value ?? string.Empty;

                Assert.False(string.IsNullOrEmpty(cookieString));
                Assert.Equal(developmentItemId.ToString(), cookieString);
                Assert.NotNull(Context.Item);
            }
        }

        [Fact]
        public void SetRecentlyViewedCookieProcessor_DevelopmentCookie_ExceedNumberOfCookieValues()
        {
            var requestArgs = GetHttpRequestArgs();

            var firstDevelopmentItemId = ID.NewID;
            var cookieValue = firstDevelopmentItemId.ToString();

            CreateFakeItem(
                "Development 1",
                "Development 1",
                firstDevelopmentItemId,
                Feature.Developments.Templates.Pages.DevelopmentPage.ID);

            for (int i = 0; i < Feature.Developments.Constants.Cookies.MaxNbForStoredDevelopmentsInCookie + 1; i++)
            {
                var developmentItemId = ID.NewID;
                cookieValue += $"|{developmentItemId}";

                CreateFakeItem(
                    $"Development {i + 2}",
                    $"Development {i + 2}",
                    developmentItemId,
                    Feature.Developments.Templates.Pages.DevelopmentPage.ID);
            }

            requestArgs.HttpContext.Request.Cookies.Add(new HttpCookie(Feature.Developments.Constants.Cookies.RecentlyViewedDevelopments, cookieValue));

            using (new SiteContextSwitcher(GetFakeContext()))
            {
                var developmentItem = _db.GetItem(firstDevelopmentItemId);

                Context.Database = _db.Database;
                Context.Item = developmentItem;

                var setRecentlyViewedCookieProcessor = new SetRecentlyViewedCookieProcessor();
                setRecentlyViewedCookieProcessor.Process(requestArgs);

                var cookieString = requestArgs.HttpContext.Response.Cookies[Feature.Developments.Constants.Cookies.RecentlyViewedDevelopments]?.Value ?? string.Empty;
                Assert.False(string.IsNullOrEmpty(cookieString));

                var firstDevelopmentFromCookie = cookieString.Split(new char[] { '|' }, StringSplitOptions.RemoveEmptyEntries).FirstOrDefault(id => id.Equals(firstDevelopmentItemId.ToString()));
                Assert.Equal(firstDevelopmentItemId.ToString(), firstDevelopmentFromCookie);
            }
        }

        [Fact]
        public void SetRecentlyViewedCookieProcessor_DevelopmentCookie_IsNotSet()
        {
            var requestArgs = GetHttpRequestArgs();

            var developmentItemId = ID.NewID;

            var fakeDevelopmentItem = CreateFakeItem(
                "Development",
                "Development 1",
                developmentItemId,
                Feature.Developments.Templates.Pages.DevelopmentPage.ID);

            using (new SiteContextSwitcher(GetFakeContext()))
            {
                var developmentItem = _db.GetItem(fakeDevelopmentItem.FullPath);

                Context.Database = _db.Database;
                Context.Item = developmentItem;

                var setRecentlyViewedCookieProcessor = new SetRecentlyViewedCookieProcessor();
                setRecentlyViewedCookieProcessor.Process(requestArgs);

                var cookieString = requestArgs.HttpContext.Response.Cookies[Feature.Developments.Constants.Cookies.RecentlyViewedDevelopments]?.Value ?? string.Empty;

                Assert.False(string.IsNullOrEmpty(cookieString));
                Assert.Equal(developmentItemId.ToString(), cookieString);
                Assert.NotNull(Context.Item);
            }
        }

        private DbItem CreateFakeItem(string itemName, string itemTitle, ID itemId, ID itemTemplateId)
        {
            var dbItem = new DbItem(itemName, itemId, itemTemplateId) { { "Title", itemTitle ?? string.Empty } };
            _db.Add(dbItem);

            return dbItem;
        }

        private static FakeSiteContext GetFakeContext(string databaseName = MasterDbName, string websiteName = WebsiteName, string rootPath = RootPath)
        {
            return new FakeSiteContext(new StringDictionary
            {
                ["database"] = databaseName,
                ["name"] = websiteName,
                ["rootPath"] = rootPath
            });
        }

        private static HttpRequestArgs GetHttpRequestArgs(string url = null)
        {
            var httpRequest = new HttpRequest(string.Empty, url ?? LocalUrl, string.Empty)
            {
                Browser = new HttpBrowserCapabilities
                {
                    Capabilities = new Dictionary<string, string> { ["browser"] = "chrome" }
                }
            };
            var httpResponse = new HttpResponse(new StringWriter());
            var httpContext = new HttpContext(httpRequest, httpResponse);
            HttpContext.Current = httpContext;
            var requestArgs = Substitute.For<HttpRequestArgs>(new HttpContextWrapper(httpContext), HttpRequestType.End);

            return requestArgs;
        }
    }
}
