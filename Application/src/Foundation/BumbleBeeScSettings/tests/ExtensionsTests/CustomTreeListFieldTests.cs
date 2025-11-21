using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.BumbleBeeScSettings.Utils;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Sitecore.Collections;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Sites;
using System;
using System.Collections.Generic;
using System.IO;
using System.Web;
using Xunit;

namespace BG.Foundation.BumbleBeeScSettings.Tests.ExtensionsTests
{
    public class CustomTreeListFieldTests : IDisposable
    {
        private readonly Db _db;
        private readonly ICustomLookupSources _substituteCustomLookupSources;
        private const string DataSource = "query:./ancestor-or-self::*[comparecaseinsensitive(@@templatename,'layouttheme')]//*";

        public CustomTreeListFieldTests()
        {
            _db = new Db();
            _substituteCustomLookupSources = Substitute.For<ICustomLookupSources>();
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
        public void CustomTreeListField_SourceNotStartingWithQuery_ReturnsDataSource()
        {
            SetHttpContext();

            var dataSourceId = ID.NewID.ToString();
            var customTreeListField = new CustomTreeListField
            {
                DataSource = dataSourceId
            };

            var result = customTreeListField.DataSource;

            Assert.NotNull(result);
            Assert.NotEmpty(result);
            Assert.Equal(dataSourceId, result);
        }

        [Fact]
        public void CustomTreeListField_SourceStartingWithQuery_ReturnsNull()
        {
            SetHttpContext();

            var fakeSiteContext = SetFakeContext();
            using (new SiteContextSwitcher(fakeSiteContext))
            {
                var customTreeListField = new CustomTreeListField
                {
                    DataSource = DataSource
                };

                var result = customTreeListField.DataSource;

                Assert.Null(result);
            }
        }

        [Fact]
        public void CustomTreeListField_SourceStartingWithQuery_ReturnsValue()
        {
            SetHttpContext();

            var linkFieldContainerId = SetDbItems();
            var item = _db.GetItem(linkFieldContainerId);
            var homeItem = _db.GetItem("/sitecore/content/GroupWebsite/Home");

            _substituteCustomLookupSources.GetItem(item, DataSource).ReturnsForAnyArgs(homeItem);

            var fakeSiteContext = SetFakeContext();
            using (new SiteContextSwitcher(fakeSiteContext))
            {
                var customTreeListField = new CustomTreeListField(_substituteCustomLookupSources)
                {
                    DataSource = DataSource,
                    ItemID = linkFieldContainerId.ToString()
                };

                var result = customTreeListField.DataSource;

                Assert.NotNull(result);
                Assert.NotEmpty(result);
                Assert.Equal(homeItem.Paths.FullPath, result);
            }
        }

        [Fact]
        public void CustomTreeListField_SourceStartingWithQuery_ThrowsException()
        {
            SetHttpContext();

            var linkFieldContainerId = SetDbItems();
            var item = _db.GetItem(linkFieldContainerId);

            _substituteCustomLookupSources.GetItem(item, DataSource).ThrowsForAnyArgs(new Exception());

            var fakeSiteContext = SetFakeContext();
            using (new SiteContextSwitcher(fakeSiteContext))
            {
                var customTreeListField = new CustomTreeListField(_substituteCustomLookupSources)
                {
                    DataSource = DataSource,
                    ItemID = linkFieldContainerId.ToString()
                };

                var result = customTreeListField.DataSource;

                Assert.Null(result);
            }
        }

        private ID SetDbItems()
        {
            var linkFieldsContainerId = ID.NewID;
            var layoutTheme = new DbTemplate("layouttheme", ID.NewID);
            var dbGroupWebsite = new DbItem("GroupWebsite", layoutTheme.ID)
            {
                new DbItem("Home", ID.NewID)
                {
                    new DbItem("About us", ID.NewID),
                    new DbItem("News and Insights", ID.NewID),
                    new DbItem("LinkFieldsContainer", linkFieldsContainerId)
                    {
                        new DbField("Link Items", ID.NewID)
                        {
                            Source = DataSource
                        }
                    }
                }
            };

            _db.Add(dbGroupWebsite);

            return linkFieldsContainerId;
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
        }

        private static FakeSiteContext SetFakeContext()
        {
            return new FakeSiteContext(new StringDictionary
            {
                ["rootPath"] = "/sitecore/content",
                ["database"] = "master",
                ["content"] = "master"
            });
        }
    }
}
