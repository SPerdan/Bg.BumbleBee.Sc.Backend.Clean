using System;
using BG.Foundation.BumbleBeeScSettings.Services;
using NSubstitute;
using NSubstitute.Core.Arguments;
using Sitecore.Abstractions;
using Sitecore.Collections;
using Sitecore.Data;
using Sitecore.Data.Items;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Resources.Media;
using Sitecore.Sites;
using Xunit;

namespace BG.Foundation.BumbleBeeScSettings.Tests.ServicesTests
{
    public class CustomMediaServiceProviderTests : IDisposable
    {
        private readonly CustomMediaServiceProvider _customMediaServiceProvider;
        private readonly BaseMediaManager _baseMediaManager;
        private readonly Db _db;

        public CustomMediaServiceProviderTests()
        {
            _db = new Db();

            _baseMediaManager = Substitute.For<BaseMediaManager>();
            _customMediaServiceProvider = new CustomMediaServiceProvider(_baseMediaManager);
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
        public void CustomMediaServiceProvider_GetMediaUrl_EEMode()
        {
            // Arrange
            _baseMediaManager.GetMediaUrl(Arg.Any<MediaItem>()).Returns("https://image");
            var fakeSiteContext = new FakeSiteContext(
                new StringDictionary
                {
                    {"enableWebEdit", "true"},
                    {"masterDatabase", "master"},
                });
            var dbItem = new DbItem("MediaItem", ID.NewID);
            _db.Add(dbItem);
            var item = _db.GetItem(dbItem.ID);

            using (new SiteContextSwitcher(fakeSiteContext))
            {
                Sitecore.Context.Site.SetDisplayMode(DisplayMode.Edit, DisplayModeDuration.Remember);

                // Act
                var url = _customMediaServiceProvider.GetMediaUrl(new MediaItem(item));

                // Assert
                Assert.Equal("https://image", url);
            }
        }

        [Fact]
        public void CustomMediaServiceProvider_GetMediaUrl_Microsite()
        {
            // Arrange
            _baseMediaManager.GetMediaUrl(Arg.Any<MediaItem>()).Returns("https://dev.test.com/media/item");
            var siteContext = SetFakeSiteContext("microsite1", "test.microsite1.local");
            var dbItem = new DbItem("MediaItem", ID.NewID);
            _db.Add(dbItem);
            var item = _db.GetItem(dbItem.ID);

            using (new SiteContextSwitcher(siteContext))
            {
                // Act
                var url = _customMediaServiceProvider.GetMediaUrl(new MediaItem(item));

                // Assert
                Assert.Equal("https://test.microsite1.local/media/item", url);
            }
        }

        [Fact]
        public void CustomMediaServiceProvider_GetMediaUrlWithOptions_Microsite()
        {
            // Arrange
            _baseMediaManager.GetMediaUrl(Arg.Any<MediaItem>(), Arg.Any<MediaUrlOptions>()).Returns("https://dev.test.com/media/item");
            var siteContext = SetFakeSiteContext("microsite1", "test.microsite1.local");
            var dbItem = new DbItem("MediaItem", ID.NewID);
            _db.Add(dbItem);
            var item = _db.GetItem(dbItem.ID);

            using (new SiteContextSwitcher(siteContext))
            {
                // Act
                var url = _customMediaServiceProvider.GetMediaUrl(new MediaItem(item), new MediaUrlOptions());

                // Assert
                Assert.Equal("https://test.microsite1.local/media/item", url);
            }
        }

        [Fact]
        public void CustomMediaServiceProvider_GetMediaUrl_OtherSite()
        {
            // Arrange
            _baseMediaManager.GetMediaUrl(Arg.Any<MediaItem>()).Returns("https://dev.test.com/media/item");
            var siteContext = SetFakeSiteContext("shell", "");
            var dbItem = new DbItem("MediaItem", ID.NewID);
            _db.Add(dbItem);
            var item = _db.GetItem(dbItem.ID);

            using (new SiteContextSwitcher(siteContext))
            {
                // Act
                var url = _customMediaServiceProvider.GetMediaUrl(new MediaItem(item));

                // Assert
                Assert.Equal("https://dev.test.com/media/item", url);
            }
        }

        [Fact]
        public void CustomMediaServiceProvider_GetMediaUrlWithOptions_OtherSite()
        {
            // Arrange
            _baseMediaManager.GetMediaUrl(Arg.Any<MediaItem>(), Arg.Any<MediaUrlOptions>()).Returns("https://dev.test.com/media/item");
            var siteContext = SetFakeSiteContext("shell", "");
            var dbItem = new DbItem("MediaItem", ID.NewID);
            _db.Add(dbItem);
            var item = _db.GetItem(dbItem.ID);

            using (new SiteContextSwitcher(siteContext))
            {
                // Act
                var url = _customMediaServiceProvider.GetMediaUrl(new MediaItem(item), new MediaUrlOptions());

                // Assert
                Assert.Equal("https://dev.test.com/media/item", url);
            }
        }

        private static FakeSiteContext SetFakeSiteContext(string name, string host)
        {
            // Arrange
            return new FakeSiteContext(new StringDictionary()
            {
                ["rootPath"] = "/sitecore/content/BGTenant/GroupWebsite",
                ["database"] = "master",
                ["name"] = name,
                ["hostName"] = host
            });
        }
    }
}
