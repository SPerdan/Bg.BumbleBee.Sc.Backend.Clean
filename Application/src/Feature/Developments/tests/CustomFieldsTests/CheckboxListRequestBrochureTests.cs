using BG.Feature.Developments.CustomFields;
using BG.Feature.Developments.Tests.Helpers;
using Sitecore;
using Sitecore.Collections;
using Sitecore.Data;
using Sitecore.ExperienceForms.Mvc.Models;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Sites;
using System;
using System.Collections.Generic;
using System.IO;
using System.Web;
using Xunit;

namespace BG.Feature.Developments.Tests.CustomFieldsTests
{
    public class CheckboxListRequestBrochureTests : CheckboxListRequestBrochure, IDisposable
    {
        private readonly Db _db;

        public CheckboxListRequestBrochureTests()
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
            if (!disposing || _db == null)
            {
                return;
            }
            _db.Dispose();
        }

        [Fact]
        public void InitializeDataSourceSettings_Default_ReturnsData()
        {
            //arrange
            SetHttpContext();

            var dbDevelopmentItem = new DbItem("CurrentPage", ID.NewID, Templates.Pages.DevelopmentPage.ID)
            {
                {FieldIDs.LayoutField, DevelopmentsHelper.SetLayout(_db,true,Constants.PlaceholderKeys.SimpleCarousel)}
            };

            _db.Add(dbDevelopmentItem);
            var developmentItem = _db.GetItem(dbDevelopmentItem.ID);

            var siteContext = GetSiteContext();

            using (new SiteContextSwitcher(siteContext))
            {
                Context.Item = developmentItem;

                //act
                InitializeDataSourceSettings(developmentItem);

                //assert
                Assert.NotEmpty(Items);
            }
        }

        [Fact]
        public void InitializeDataSourceSettings_NullDevelopmentItem_ReturnsEmpty()
        {
            //arrange
            var dbItem = new DbItem("CurrentPage", ID.NewID, ID.NewID);

            _db.Add(dbItem);
            var item = _db.GetItem(dbItem.ID);

            var siteContext = GetSiteContext();

            using (new SiteContextSwitcher(siteContext))
            {
                Context.Item = item;

                //act
                InitializeDataSourceSettings(item);

                //assert
                Assert.Empty(Items);
            }
        }

        [Theory]
        [InlineData("WithQs")]
        [InlineData("WithoutQs")]
        public void InitializeDataSourceSettings_NullSettings_ReturnsEmpty(string testCheck)
        {
            //arrange
            var developmentId = ID.NewID;

            var queryString = "";
            if (testCheck.Equals("WithQs"))
            {
                queryString =
                    $"{Foundation.BumbleBeeScSettings.Constants.QueryStrings.DevelopmentId}={developmentId}&{Foundation.BumbleBeeScSettings.Constants.QueryStrings.FormMode}";
            }

            SetHttpContext(queryString);

            var dbItem = new DbItem("CurrentPage", ID.NewID, Templates.Pages.PropertyPage.ID);

            var dbPropertyItem = new DbItem("property", developmentId, Templates.Pages.PropertyPage.ID)
            {
                {FieldIDs.LayoutField, DevelopmentsHelper.SetLayout(_db)}
            };

            _db.Add(dbItem);
            _db.Add(dbPropertyItem);

            var item = _db.GetItem(dbItem.ID);

            var siteContext = GetSiteContext();

            using (new SiteContextSwitcher(siteContext))
            {
                Context.Item = item;

                //act
                InitializeDataSourceSettings(item);

                //assert
                Assert.Empty(Items);
            }
        }

        [Fact]
        public void InitializeDataSourceSettings_WithQs_ReturnsEmpty()
        {
            //arrange
            const string queryString = Foundation.BumbleBeeScSettings.Constants.QueryStrings.FormMode + "=test";
            SetHttpContext(queryString);

            var dbItem = new DbItem("CurrentPage", ID.NewID, ID.NewID);

            _db.Add(dbItem);
            var item = _db.GetItem(dbItem.ID);

            var siteContext = GetSiteContext();

            using (new SiteContextSwitcher(siteContext))
            {
                Context.Item = item;

                //act
                InitializeDataSourceSettings(item);

                //assert
                Assert.Empty(Items);
            }
        }

        [Fact]
        public void InitializeDataSourceSettings_NoBrochures_ReturnsEmpty()
        {
            //arrange
            SetHttpContext();

            var dbDevelopmentItem = new DbItem("CurrentPage", ID.NewID, Templates.Pages.PhasePage.ID)
            {
                {FieldIDs.LayoutField, DevelopmentsHelper.SetLayout(_db)},
            };

            _db.Add(dbDevelopmentItem);
            var developmentItem = _db.GetItem(dbDevelopmentItem.ID);

            var siteContext = GetSiteContext();

            using (new SiteContextSwitcher(siteContext))
            {
                Context.Item = developmentItem;

                //act
                InitializeDataSourceSettings(developmentItem);

                //assert
                Assert.Empty(Items);
            }
        }

        [Fact]
        public void UpdateDataSourceSettings_Default_ThrowsException()
        {
            //arrange
            SetHttpContext();

            var dbDevelopmentItem = new DbItem("CurrentPage", ID.NewID, Templates.Pages.PhasePage.ID)
            {
                {FieldIDs.LayoutField, DevelopmentsHelper.SetLayout(_db,true,Constants.PlaceholderKeys.SimpleCarousel)}
            };

            _db.Add(dbDevelopmentItem);
            var developmentItem = _db.GetItem(dbDevelopmentItem.ID);

            var siteContext = GetSiteContext();

            using (new SiteContextSwitcher(siteContext))
            {
                Context.Item = developmentItem;

                var listItem = new ListFieldItem()
                {
                    ItemId = ID.NewID.ToString(),
                    Selected = false,
                    Text = "test",
                    Value = "test1"
                };

                Items.Add(listItem);

                //assert
                Assert.NotEmpty(Items);
                Assert.Throws<NullReferenceException>(() => UpdateDataSourceSettings(developmentItem));
            }
        }

        private static void SetHttpContext(string queryString = "")
        {
            var request = new HttpRequest("", "http://tempuri.org", queryString)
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
        }

        private static FakeSiteContext GetSiteContext(string extraRootPath = "")
        {
            // Arrange
            return new FakeSiteContext(new StringDictionary()
            {
                ["database"] = "master",
                ["rootPath"] = "/sitecore/content" + extraRootPath,
                ["startItem"] = "/Home",
                ["scheme"] = "https",
                ["name"] = "websiteName",
                ["enableWebEdit"] = "false"
            });
        }
    }
}
