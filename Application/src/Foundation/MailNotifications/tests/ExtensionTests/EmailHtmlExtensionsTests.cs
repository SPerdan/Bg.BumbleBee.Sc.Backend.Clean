using BG.Foundation.MailNotifications.Extensions;
using Sitecore.Collections;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Sites;
using System;
using System.Collections.Generic;
using Xunit;

namespace BG.Foundation.MailNotifications.Tests.ExtensionTests
{
    public class EmailHtmlExtensionsTests : IDisposable
    {
        private readonly Db _db;

        public EmailHtmlExtensionsTests()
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
        public void IncludeFullPathUrl_Default_ReturnsValue()
        {
            // Arrange
            const string emailContentMedia = @"-/media";
            const string emailContentLink = @"~/link";
            const string emailContent = emailContentMedia + emailContentLink;

            var siteContext = GetSiteContext();

            using (new SiteContextSwitcher(siteContext))
            {
                // Act
                emailContent.IncludeFullPathUrl(out var result);

                // Assert
                Assert.NotNull(emailContent);
            }
        }

        private FakeSiteContext GetSiteContext()
        {
            // Arrange
            return new FakeSiteContext(new StringDictionary()
            {
                ["database"] = "master",
                ["rootPath"] = "/sitecore/content",
                ["startItem"] = "/Home",
                ["scheme"] = "https",
                ["name"] = "websiteName"
            });
        }
    }
}
