using BG.Foundation.Forms.Extensions;
using BG.Foundation.Forms.Tests.Helpers;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Mvc.Helpers;
using Sitecore.Mvc.Presentation;
using Sitecore.Sites;
using System;
using System.Collections.Generic;
using System.IO;
using System.Web;
using System.Web.Mvc;
using Xunit;
using StringDictionary = Sitecore.Collections.StringDictionary;

namespace BG.Foundation.Forms.Tests.ExtensionsTests
{
    public class HtmlHelpersTests : IDisposable
    {
        private readonly Db _db;

        public HtmlHelpersTests()
        {
            _db = new Db();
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
            }
        }

        [Fact]
        public void IsExperienceFormsEditMode_Default_ReturnsFalse()
        {
            var viewDataContainer = new ViewDataContainer(new ViewDataDictionary());

            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var sitecoreHelper = new SitecoreHelper(new HtmlHelper(new ViewContext(), viewDataContainer));
                var result = sitecoreHelper.IsExperienceFormsEditMode();

                Assert.False(result);
            }
        }

        [Fact]
        public void GetCurrentItemFromAjaxFormCall_NoHttpContext_ReturnsNull()
        {
            HttpContext.Current = new HttpContext(
                new HttpRequest("", "http://tempuri.org", string.Empty),
                new HttpResponse(new StringWriter())
            );
            var result = HtmlHelpers.GetCurrentItemFromAjaxFormCall();

            Assert.Null(result);
        }

        [Fact]
        public void GetCurrentItemFromAjaxFormCall_Default_ReturnsNull()
        {
            SetTestItem();
            SetHttpContext();

            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var result = HtmlHelpers.GetCurrentItemFromAjaxFormCall();

                Assert.NotNull(result);
            }
        }

        private void SetTestItem()
        {
            var dbItem = new DbItem("my-item", ID.NewID);
            _db.Add(dbItem);
            _db.GetItem(dbItem.ID);
        }

        private static void SetHttpContext()
        {
            var request = new HttpRequest("", "http://tempuri.org", string.Empty)
            {
                Browser = new HttpBrowserCapabilities
                {
                    Capabilities = new Dictionary<string, string> { ["browser"] = "chrome" }
                }
            };
            HttpContext.Current = new HttpContext(
                request,
                new HttpResponse(new StringWriter())
            );

            HttpContext.Current.Request.Headers.AddValue("Referer", "http://dev.berkeley.local/my-item");
            HttpContext.Current.Request.Headers.AddValue("X-Requested-With", "XMLHttpRequest");
        }

        private static FakeSiteContext SetFakeContext()
        {
            // Arrange
            return new FakeSiteContext(new StringDictionary
            {
                ["rootPath"] = "/sitecore/content",
                ["database"] = "master",
                ["virtualFolder"] = "/"
            });
        }
    }
}
