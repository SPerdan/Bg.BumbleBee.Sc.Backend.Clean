using BG.Project.BGWebsite.Pipelines;
using Sitecore;
using Sitecore.Collections;
using Sitecore.Data.Items;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Globalization;
using Sitecore.Pipelines.HttpRequest;
using Sitecore.Sites;
using Sitecore.Web;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Web;
using Xunit;

namespace BG.Project.BGWebsite.Tests.PipelinesTests
{
    public class CustomLanguageResolverTests : IDisposable
    {
        Db _db { get; }

        private static readonly string LocalUrl = $"{Domain}{RootPath}/{ItemName}";
        private const string Domain = "http://dev.berkeley.local";
        private const string RootPath = "/sitecore/content";
        private const string MasterDbName = "master";
        private const string WebsiteName = "BKWebsite";
        private const string ItemName = "Item";

        private readonly FakeSiteContext SiteContext;
        private readonly HttpRequestArgs RequestArgs;

        public CustomLanguageResolverTests()
        {
            Context.Items.Clear();
            Context.Database = null;
            HttpContext.Current = null;
            _db = new Db();

            SiteContext = SetFakeContext();
            RequestArgs = SetHttpRequestArgs(LocalUrl, string.Empty);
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
        public void CustomLanguageResolver_Args_Null()
        {
            var resolver = new CustomLanguageResolver();
            resolver.Process(null);

            Assert.Null(Context.Site);
        }

        [Fact]
        public void CustomLanguageResolver_ContextSite_Null()
        {
            Assert.NotNull(RequestArgs);

            var resolver = new CustomLanguageResolver();
            resolver.Process(RequestArgs);

            Assert.Null(Context.Site);
        }

        [Fact]
        public void CustomLanguageResolver_ContextSiteName_NotValid()
        {
            Assert.NotNull(RequestArgs);
            var invalidSiteContext = SetFakeContext(websiteName: "test");

            using (new SiteContextSwitcher(invalidSiteContext))
            {
                var resolver = new CustomLanguageResolver();
                resolver.Process(RequestArgs);

                Assert.NotNull(Context.Site);
                Assert.NotEqual(WebsiteName, Context.Site.Name);
            }
        }

        [Fact]
        public void CustomLanguageResolver_ContextItem_NotValid()
        {
            Assert.NotNull(RequestArgs);

            using (new SiteContextSwitcher(SiteContext))
            {
                Context.Item = null;

                var resolver = new CustomLanguageResolver();
                resolver.Process(RequestArgs);

                Assert.NotNull(Context.Site);
            }
        }

        [Theory]
        [InlineData("http://mysite/my-home/404")]
        [InlineData("http://mysite/my-home/api/test")]
        public void CustomLanguageResolver_LocalPathOrUrl_NotValid(string url)
        {
            var reqArgs = SetHttpRequestArgs(url, string.Empty);
            Assert.NotNull(reqArgs);

            using (new SiteContextSwitcher(SiteContext))
            {
                var resolver = new CustomLanguageResolver();
                resolver.Process(reqArgs);

                Assert.NotNull(Context.Site);
            }
        }

        [Fact]
        public void CustomLanguageResolver_Language_MissingValue()
        {
            var siteContextWithInvalidLanguage = SetFakeContext(language: string.Empty);
            Assert.NotNull(RequestArgs);

            using (new SiteContextSwitcher(siteContextWithInvalidLanguage))
            {
                var resolver = new CustomLanguageResolver();
                resolver.Process(RequestArgs);

                Assert.NotNull(Context.Site);
                Assert.Equal(string.Empty, Context.Site.SiteInfo.Language);
            }
        }

        [Fact]
        public void CustomLanguageResolver_Default_NotMyHomePlusItemAndNotDefaultLanguage()
        {
            var siteContextWithValidLanguage = SetFakeContext();

            Assert.NotNull(RequestArgs);

            using (new SiteContextSwitcher(siteContextWithValidLanguage))
            {
                Context.Language = Language.Parse("zh-CN");

                var resolver = new CustomLanguageResolver();
                resolver.Process(RequestArgs);

                Assert.NotNull(Context.Site);
                Assert.Equal("en", Context.Language.Name);
            }
        }

        [Fact]
        public void CustomLanguageResolver_Default_MyHomePlusItemAndLanguageSwitched()
        {
            var siteContextWithValidLanguage = SetFakeContext();

            const string langCookieValue = "en";

            var reqArgs = SetHttpRequestArgs("http://mysite/my-home/developments/dev1", string.Empty, langCookieValue);
            Assert.NotNull(reqArgs);

            using (new SiteContextSwitcher(siteContextWithValidLanguage))
            {
                var resolver = new CustomLanguageResolver();
                resolver.Process(reqArgs);

                Assert.NotNull(Context.Site);
                Assert.Equal("en", Context.Language.Name);
            }
        }

        [Fact]
        public void CustomLanguageResolver_Default_MyHomePlusItemAndLanguageNotSwitched()
        {
            var siteContextWithValidLanguage = SetFakeContext();

            const string langCookieValue = "zh-CN";
            
            var reqArgs = SetHttpRequestArgs("http://mysite/my-home/developments/dev1", string.Empty, langCookieValue);
            Assert.NotNull(reqArgs);

            using (new SiteContextSwitcher(siteContextWithValidLanguage))
            {
                var resolver = new CustomLanguageResolver();
                resolver.Process(reqArgs);

                Assert.NotNull(Context.Site);
                Assert.Equal("zh-CN", Context.Language.Name);
            }
        }

        private static FakeSiteContext SetFakeContext(string databaseName = MasterDbName, string websiteName = WebsiteName, string rootPath = RootPath, string language = "en")
        {
            return new FakeSiteContext(new StringDictionary
            {
                ["database"] = databaseName,
                ["name"] = websiteName,
                ["rootPath"] = rootPath,
                ["language"] = language
            });
        }

        private static HttpRequestArgs SetHttpRequestArgs(string url, string queryString, string cookie = null)
        {
            var httpRequest = new HttpRequest(string.Empty, url, queryString)
            {
                Browser = new HttpBrowserCapabilities
                {
                    Capabilities = new Dictionary<string, string> { ["browser"] = "chrome" }
                },
                Cookies = { new HttpCookie(Foundation.CookiesManager.Constants.CookieSettings.MhpLanguageCookieName, cookie) }
            };
            var httpResponse = new HttpResponse(new StringWriter());
            var httpContext = new HttpContext(httpRequest, httpResponse);

            HttpContext.Current = httpContext;

            var requestArgs = new HttpRequestArgs(new HttpContextWrapper(httpContext), HttpRequestType.End);
            var property = requestArgs.GetType().GetProperty("Url", BindingFlags.Public | BindingFlags.Instance);
            property?.SetValue(requestArgs, new RequestUrl(new HttpRequestWrapper(httpContext.Request)));

            return requestArgs;
        }
    }
}
