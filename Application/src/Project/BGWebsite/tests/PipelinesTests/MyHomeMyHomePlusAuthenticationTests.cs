using BG.Project.BGWebsite.Pipelines;
using NSubstitute;
using Sitecore;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Pipelines.HttpRequest;
using Sitecore.Security.Accounts;
using Sitecore.Sites;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Text;
using System.Web;
using Sitecore.Data;
using Xunit;
using StringDictionary = Sitecore.Collections.StringDictionary;

namespace BG.Project.BGWebsite.Tests.PipelinesTests
{
    public class MyHomeMyHomePlusAuthenticationTests : IDisposable
    {
        private readonly Db _db;

        public MyHomeMyHomePlusAuthenticationTests()
        {
            _db = new Db(Constants.SitecoreData.WebDatabase);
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
                _db?.Dispose();
            }
        }

        [Fact]
        public void MyHomeMyHomePlusAuthentication_NullDb_NoValue()
        {
            var requestArgs = SetHttpRequestArgs("http://dev.berkeley.local/");

            using (new SiteContextSwitcher(new FakeSiteContext("")))
            {
                var processor = new MyHomeMyHomePlusAuthentication();
                processor.Process(requestArgs);
                Assert.Null(Context.Database);
            }
        }

        [Fact]
        public void MyHomeMyHomePlusAuthentication_SendToLoginPage_NoValue()
        {
            const string localUrl = "http://dev.berkeley.local/my-home/profile";
            var requestArgs = SetHttpRequestArgs(localUrl);
            requestArgs.LocalPath.ReturnsForAnyArgs(localUrl);
            requestArgs.PermissionDenied = true;

            var fakeSiteContext = SetFakeContext(Constants.SitecoreData.WebDatabase);
            using (new SiteContextSwitcher(fakeSiteContext))
            {
                var processor = new MyHomeMyHomePlusAuthentication();
                processor.Process(requestArgs);
                Assert.NotNull(Context.Site);
            }
        }

        [Fact]
        public void MyHomeMyHomePlusAuthentication_SendToDashboardPage_NoValue()
        {
            const string localUrl = "http://dev.berkeley.local/my-home/developments";
            var requestArgs = SetHttpRequestArgs(localUrl);
            requestArgs.LocalPath.ReturnsForAnyArgs(localUrl);
            requestArgs.PermissionDenied = true;

            var fakeSiteContext = SetFakeContext(Constants.SitecoreData.WebDatabase);
            using (new SiteContextSwitcher(fakeSiteContext))
            using (new UserSwitcher("extranet\\Anonymus", true))
            {
                var processor = new MyHomeMyHomePlusAuthentication();
                processor.Process(requestArgs);
                Assert.NotNull(Context.Site);
            }
        }

        [Fact]
        public void MyHomeMyHomePlusAuthentication_IsPreviewPage_NoValue()
        {
            const string queryString = "pageMode=preview";
            const string localUrl = "http://dev.berkeley.local/my-home/developments";
            var requestArgs = SetHttpRequestArgs(localUrl, queryString);

            var fakeSiteContext = SetFakeContext(Constants.SitecoreData.WebDatabase);
            using (new SiteContextSwitcher(fakeSiteContext))
            {
                var processor = new MyHomeMyHomePlusAuthentication();
                processor.Process(requestArgs);
                Assert.NotNull(Context.Site);
            }
        }

        [Fact]
        public void MyHomeMyHomePlusAuthentication_IsPreviewPage_NoContentManagement_NoValue()
        {
            ConfigurationManager.AppSettings[Foundation.BumbleBeeScSettings.Constants.MachineRoles.RoleAttribute] =
                "ContentDelivery";
            const string queryString = "pageMode=preview";
            const string localUrl = "http://dev.berkeley.local/my-home/developments";
            var requestArgs = SetHttpRequestArgs(localUrl, queryString);

            var dbHome = new DbItem("Home", ID.NewID);
            _db.Add(dbHome);

            var fakeSiteContext = SetFakeContext(Constants.SitecoreData.WebDatabase);
            using (new SiteContextSwitcher(fakeSiteContext))
            {
                var processor = new MyHomeMyHomePlusAuthentication();
                processor.Process(requestArgs);
                Assert.NotNull(Context.Site);
            }
        }

        private static FakeSiteContext SetFakeContext(string databaseName)
        {
            return new FakeSiteContext(new StringDictionary
            {
                ["database"] = databaseName,
                ["name"] = "BKWebsite",
                ["loginPage"] = "/api/signin",
                ["rootPath"] = "/sitecore/content",
                ["startItem"] = "/Home"
            });
        }

        private static HttpRequestArgs SetHttpRequestArgs(string url, string qs = "")
        {
            var httpRequest = new HttpRequest(string.Empty, url, qs)
            {
                Browser = new HttpBrowserCapabilities
                {
                    Capabilities = new Dictionary<string, string> { ["browser"] = "chrome" }
                },
                ContentEncoding = new UTF8Encoding()
            };

            var httpResponse = new HttpResponse(new StringWriter());
            var httpContext = new HttpContext(httpRequest, httpResponse);

            HttpContext.Current = httpContext;
            return Substitute.For<HttpRequestArgs>(new HttpContextWrapper(httpContext), HttpRequestType.End);
        }
    }
}
