using BG.Project.BGWebsite.Pipelines;
using NSubstitute;
using Sitecore;
using Sitecore.Collections;
using Sitecore.Configuration;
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

    public class HandleRequestErrorTests : IDisposable
    {
        private readonly Db _db;

        private static readonly string LocalUrl = $"{Domain}{RootPath}/{ItemName}";
        private const string Domain = "http://dev.berkeley.local";
        private const string RootPath = "/sitecore/content";
        private const string WebDbName = "web";
        private const string CoreDbName = "core";
        private const string MasterDbName = "master";
        private const string WebsiteName = "BKWebsite";
        private const string ItemName = "Item";

        private string ContextUrl =>
            Context.HttpContext.Request.CurrentExecutionFilePath.Replace(Constants.ApiPaths.SearchApi, string.Empty);

        private string ContextAccountsUrl =>
            Context.HttpContext.Request.CurrentExecutionFilePath.Replace(Constants.ApiPaths.Api, string.Empty);

        public HandleRequestErrorTests()
        {
            _db = new Db(WebDbName);
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing && _db != null)
            {
                _db.Dispose();
                HttpContext.Current = null;
                Context.Database = null;
            }
        }

        [Fact]
        public void HandleRequestError_ContextSite_NotNull()
        {
            var fakeSiteContext = SetFakeContext(CoreDbName, WebsiteName);
            var requestArgs = SetHttpRequestArgs(LocalUrl, string.Empty);
            Assert.NotNull(requestArgs);

            using (new SiteContextSwitcher(fakeSiteContext))
            {
                var processor = new HandleRequestError();
                processor.Process(requestArgs);

                Assert.NotNull(Context.Site);
            }
        }

        [Fact]
        public void HandleRequestError_ContextSiteName_NotNull()
        {
            var fakeSiteContext = SetFakeContext(CoreDbName, WebsiteName);
            var requestArgs = SetHttpRequestArgs(LocalUrl, string.Empty);

            using (new SiteContextSwitcher(fakeSiteContext))
            {
                var processor = new HandleRequestError();
                processor.Process(requestArgs);

                Assert.NotNull(Context.Site);
                Assert.True(Context.Site?.Name.Equals(Foundation.BumbleBeeScSettings.Constants.SiteData.SiteName));
            }
        }

        [Fact]
        public void HandleRequestError_DifferentContextSiteName()
        {
            var fakeSiteContext = SetFakeContext(CoreDbName, "website_fake");
            var requestArgs = SetHttpRequestArgs(LocalUrl, string.Empty);

            using (new SiteContextSwitcher(fakeSiteContext))
            {
                var processor = new HandleRequestError();
                processor.Process(requestArgs);

                Assert.NotNull(Context.Site);
                Assert.NotEqual(Context.Site.Name, Foundation.BumbleBeeScSettings.Constants.SiteData.SiteName);
            }
        }

        [Fact]
        public void HandleRequestError_CoreDatabase_NoValue()
        {
            var fakeSiteContext = SetFakeContext(CoreDbName, WebsiteName);
            var requestArgs = SetHttpRequestArgs(LocalUrl, string.Empty);

            using (new SiteContextSwitcher(fakeSiteContext))
            {
                var processor = new HandleRequestError();
                processor.Process(requestArgs);

                Assert.NotEqual(WebDbName, Context.Database.Name);
            }
        }

        [Fact]
        public void HandleRequestError_PageMode_NotNormal()
        {
            var fakeSiteContext = SetFakeContext(MasterDbName, WebsiteName, "true");
            var requestArgs = SetHttpRequestArgs(LocalUrl, string.Empty);

            using (new SiteContextSwitcher(fakeSiteContext))
            {
                Context.Site.SetDisplayMode(DisplayMode.Edit, DisplayModeDuration.Remember);
                var processor = new HandleRequestError();
                processor.Process(requestArgs);

                Assert.NotNull(Context.Site);
            }
        }

        [Fact]
        public void HandleRequestError_IgnoreUrlPrefix_NoValue()
        {
            var fakeSiteContext = SetFakeContext(WebDbName, WebsiteName);
            var requestArgs = SetHttpRequestArgs(LocalUrl, string.Empty);

            using (new SiteContextSwitcher(fakeSiteContext))
            {
                var processor = new HandleRequestError();
                processor.Process(requestArgs);

                Assert.DoesNotContain(Settings.IgnoreUrlPrefixes, t => t.Equals(ContextAccountsUrl));
                Assert.DoesNotContain(Settings.IgnoreUrlPrefixes, t => t.Equals(ContextUrl));
            }
        }

        [Fact]
        public void HandleRequestError_IgnoreUrlPrefix_HasValue()
        {
            var ignoredUrl = Settings.IgnoreUrlPrefixes.FirstOrDefault();
            var fakeSiteContext = SetFakeContext(WebDbName, WebsiteName);
            var requestArgs = SetHttpRequestArgs($"{Domain}{ignoredUrl}", string.Empty);

            using (new SiteContextSwitcher(fakeSiteContext))
            {
                var processor = new HandleRequestError();
                processor.Process(requestArgs);

                Assert.Contains(Settings.IgnoreUrlPrefixes, t => t.Equals(ContextAccountsUrl));
                Assert.Contains(Settings.IgnoreUrlPrefixes, t => t.Equals(ContextUrl));
            }
        }

        [Fact]
        public void HandleRequestError_ItemNotFound_HasValue()
        {
            var fakeSiteContext = SetFakeContext(WebDbName, WebsiteName);
            var requestArgs = SetHttpRequestArgs(LocalUrl, string.Empty);
            var notFoundItem = new DbItem("404") { { "Title", "ItemNotFound" } };
            _db.Add(notFoundItem);

            using (new SiteContextSwitcher(fakeSiteContext))
            {
                Context.Database = _db.Database;
                var processor = new HandleRequestError();
                processor.Process(requestArgs);

                Assert.NotNull(Context.Item);
                Assert.Equal(notFoundItem.Name, requestArgs.ProcessorItem.Name);
            }
        }

        [Fact]
        public void HandleRequestError_ContextItem_NotNull()
        {
            var fakeSiteContext = SetFakeContext(WebDbName, WebsiteName);
            var requestArgs = SetHttpRequestArgs(LocalUrl, string.Empty);
            var fakeHomeItem = new DbItem("Home") { { "Title", "Home Item" } };
            _db.Add(fakeHomeItem);

            using (new SiteContextSwitcher(fakeSiteContext))
            {
                var homeItem = _db.GetItem(fakeHomeItem.FullPath);
                Context.Database = _db.Database;
                Context.Item = homeItem;
                var processor = new HandleRequestError();
                processor.Process(requestArgs);

                Assert.Equal(homeItem, Context.Item);
            }
        }

        [Theory]
        [InlineData("api/sitecore")]
        [InlineData("sitecore/api")]
        [InlineData("/formbuilder")]
        public void HandleRequestError_LocalPath_When_IsAvailable(string localPath)
        {
            var fakeSiteContext = SetFakeContext(WebDbName, WebsiteName);
            var requestArgs = SetHttpRequestArgs(LocalUrl, string.Empty);
            requestArgs.LocalPath.Returns(localPath);

            using (new SiteContextSwitcher(fakeSiteContext))
            {
                Context.Database = fakeSiteContext.Database;
                var processor = new HandleRequestError();
                processor.Process(requestArgs);

            }
            Assert.Null(requestArgs.ProcessorItem);
        }
        private static FakeSiteContext SetFakeContext(string databaseName, string websiteName, string enableWebEdit = "false")
        {
            return new FakeSiteContext(new StringDictionary
            {
                ["database"] = databaseName,
                ["name"] = websiteName,
                ["rootPath"] = RootPath,
                ["enableWebEdit"] = enableWebEdit,
                [ "masterDatabase"] = "master"
            });
        }

        private static HttpRequestArgs SetHttpRequestArgs(string url, string queryString)
        {
            var httpRequest = new HttpRequest(string.Empty, url, queryString)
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
