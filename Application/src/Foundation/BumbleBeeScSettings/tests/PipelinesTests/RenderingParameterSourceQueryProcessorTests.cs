using BG.Foundation.BumbleBeeScSettings.Pipelines;
using NSubstitute;
using Sitecore;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.Pipelines.GetLookupSourceItems;
using System;
using System.Collections.Generic;
using System.IO;
using System.Web;
using System.Web.SessionState;
using Xunit;

namespace BG.Foundation.BumbleBeeScSettings.Tests.PipelinesTests
{
    public class RenderingParameterSourceQueryProcessorTests : IDisposable
    {
        Db _db { get; }

        private const string Domain = "http://dev.berkeley.local";
        private const string QueryString = "mo=mini&hdl=17EE497CAE90414893F02CA54E696FE6";
        private const string MasterDbName = "master";
        private const string SessionHdlKey = "17EE497CAE90414893F02CA54E696FE6";
        private const string ContentItemId = "{471F7567-62B0-414E-BF98-E3AB009B12BA}";
        private const string LookupSource = "query:./ancestor::*[@@templatename='LayoutTheme']/Home/Data/*[@@name='Theming']/*";
        private const string SessionHdlData =
            "showinputboxes=True&showsections=True&fields=sitecore%3a%2f%2fmaster%2f%7b725B9480-94A3-4491-8B21-5EF747FDCAD8%7d%3flang%3den%26ver%3d1%26fid%3d%7b2E04219E-7B14-432C-BC41-701032A0E413%7d%26fs%3d0%7csitecore%3a%2f%2fmaster%2f%7b725B9480-94A3-4491-8B21-5EF747FDCAD8%7d%3flang%3den%26ver%3d1%26fid%3d%7bE42027F4-766D-45A7-8CF4-29E5C94326F7%7d%26fs%3d0%26value%3dphMain%7csitecore%3a%2f%2fmaster%2f%7b725B9480-94A3-4491-8B21-5EF747FDCAD8%7d%3flang%3den%26ver%3d1%26fid%3d%7b0793DCFF-0EE7-48AD-B9D4-EF1DD24EB59B%7d%26fs%3d0%7csitecore%3a%2f%2fmaster%2f%7b725B9480-94A3-4491-8B21-5EF747FDCAD8%7d%3flang%3den%26ver%3d1%26fid%3d%7b3094D236-5985-4C4F-AE6A-E30740885532%7d%26fs%3d0%26value%3d0-sc_pipe-0-sc_pipe-0-sc_pipe-0-sc_pipe-0-sc_pipe-0-sc_pipe-0-sc_pipe-0%7csitecore%3a%2f%2fmaster%2f%7b725B9480-94A3-4491-8B21-5EF747FDCAD8%7d%3flang%3den%26ver%3d1%26fid%3d%7b485E33D4-79F1-428F-8258-2CB29BB7CC6B%7d%26fs%3d0%26value%3dtest1-sc_eq-t1-sc_a-test2-sc_eq-t2&title&dialogtitle=Control+Properties&text&icon&Preserve Sections=True&Sa\r\nve item=False&parameters=rendering%3dsitecore%3a%2f%2fmaster%2f%7b3DA12693-56EF-4054-90F0-705A29FFF06B%7d%3flang%253Den%26ver%253D1%7ccontentitem%3dsitecore%3a%2f%2fmaster%2f%7b471F7567-62B0-414E-BF98-E3AB009B12BA%7d%3flang%253Den%26ver%253D1&IsInFrame=False";

        public RenderingParameterSourceQueryProcessorTests()
        {
            _db = new Db(MasterDbName);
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
        public void RenderingParameterSourceQueryProcessor_Args_IsNull()
        {
            var renderingParameterSourceQueryProcessor = new RenderingParameterSourceQueryProcessor();

            try
            {
                renderingParameterSourceQueryProcessor.Process(null);
            }
            catch (Exception ex)
            {
                Assert.True(ex.GetType() == typeof(ArgumentNullException));
            }
        }

        [Fact]
        public void RenderingParameterSourceQueryProcessor_Source_IsNull()
        {
            var renderingParameterSourceQueryProcessor = new RenderingParameterSourceQueryProcessor();

            var args = Substitute.For<GetLookupSourceItemsArgs>();
            args.Source = string.Empty;

            renderingParameterSourceQueryProcessor.Process(args);

            Assert.Equal(args.Source, string.Empty);
        }

        [Fact]
        public void RenderingParameterSourceQueryProcessor_Source_NotNull()
        {
            var renderingParameterSourceQueryProcessor = new RenderingParameterSourceQueryProcessor();

            var args = Substitute.For<GetLookupSourceItemsArgs>();
            args.Source = "query:id=1";

            renderingParameterSourceQueryProcessor.Process(args);

            Assert.NotEqual(args.Source, string.Empty);
        }

        [Fact]
        public void RenderingParameterSourceQueryProcessor_QueryString_NotValid()
        {
            var renderingParameterSourceQueryProcessor = new RenderingParameterSourceQueryProcessor();

            var args = Substitute.For<GetLookupSourceItemsArgs>();
            args.Source = "query:id=1";

            SetHttpContext(Domain, "/test?id=2");

            renderingParameterSourceQueryProcessor.Process(args);

            Assert.NotEqual(args.Source, string.Empty);
        }

        [Fact]
        public void RenderingParameterSourceQueryProcessor_QueryString_Valid()
        {
            var renderingParameterSourceQueryProcessor = new RenderingParameterSourceQueryProcessor();

            var args = Substitute.For<GetLookupSourceItemsArgs>();
            args.Source = "query:hdl=1";

            SetHttpContext(Domain, "hdl=2");

            renderingParameterSourceQueryProcessor.Process(args);

            Assert.NotEqual(args.Source, string.Empty);
        }

        [Fact]
        public void RenderingParameterSourceQueryProcessor_ContentItem_Valid()
        {
            var renderingParameterSourceQueryProcessor = new RenderingParameterSourceQueryProcessor();
            var args = Substitute.For<GetLookupSourceItemsArgs>();

            args.Source = LookupSource;
            SetHttpContext(Domain, QueryString);
            CreateFakeItem("Test Item", "Test Item", new ID(ContentItemId));
            Context.Database = _db.Database;
            var contentItem = _db.Database.GetItem(new ID(ContentItemId));
            renderingParameterSourceQueryProcessor.Process(args);

            Assert.NotEqual(args.Source, string.Empty);
            Assert.NotNull(contentItem);
            Assert.NotNull(args.Item);
            Assert.Equal(contentItem.ID, args.Item.ID);
        }

        private void CreateFakeItem(string itemName, string itemTitle, ID itemId)
        {
            var dbItem = new DbItem(itemName, itemId) { { "Title", itemTitle ?? string.Empty } };
            _db.Add(dbItem);
        }

        private static void SetHttpContext(string url, string queryString = null)
        {
            var httpRequest = new HttpRequest(string.Empty, url, queryString ?? string.Empty)
            {
                Browser = new HttpBrowserCapabilities
                {
                    Capabilities = new Dictionary<string, string> { ["browser"] = "chrome" }
                }
            };
            var httpResponse = new HttpResponse(new StringWriter());
            var sessionStateContainer = new HttpSessionStateContainer("sessionId", new SessionStateItemCollection(),
                new HttpStaticObjectsCollection(), 4000, true, HttpCookieMode.UseCookies, SessionStateMode.InProc,
                false);
            var httpContext = new HttpContext(httpRequest, httpResponse);
            SessionStateUtility.AddHttpSessionStateToContext(httpContext, sessionStateContainer);
            httpContext.Session[SessionHdlKey] = SessionHdlData;

            HttpContext.Current = httpContext;
        }
    }
}
