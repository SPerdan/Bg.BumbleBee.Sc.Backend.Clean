using BG.Project.BGWebsite.Pipelines;
using NSubstitute;
using Sitecore;
using Sitecore.Abstractions;
using Sitecore.Collections;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Mvc.Pipelines.Response.GetPageItem;
using Sitecore.Sites;
using System;
using Xunit;

namespace BG.Project.BGWebsite.Tests.PipelinesTests
{
    public class PageItemProcessorErrorTests : IDisposable
    {
        Db _db { get; }

        private static readonly string LocalUrl = $"{Domain}{RootPath}/{ItemName}";
        private const string Domain = "http://dev.berkeley.local";
        private const string RootPath = "/sitecore/content";
        private const string WebDbName = "web";
        private const string WebsiteName = "BKWebsite";
        private const string ItemName = "Item";

        public PageItemProcessorErrorTests()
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
            if (disposing)
            {
                _db?.Dispose();
            }
        }

        [Fact]
        public void PageItemProcessorError_ContextSite_NotNull()
        {
            var fakeSiteContext = SetFakeContext(WebDbName, WebsiteName);
            var pageItemArgs = Substitute.For<GetPageItemArgs>();

            using (new SiteContextSwitcher(fakeSiteContext))
            {
                var processor = new PageItemProcessorError(Substitute.For<BaseClient>());
                processor.Process(pageItemArgs);

                Assert.NotNull(Context.Site);
            }
        }

        [Fact]
        public void PageItemProcessorError_ContextSite_Null()
        {
            Context.Site = null;
            var pageItemArgs = Substitute.For<GetPageItemArgs>();

            var processor = new PageItemProcessorError(Substitute.For<BaseClient>());
            processor.Process(pageItemArgs);

            Assert.Null(Context.Site);
        }

        [Fact]
        public void PageItemProcessorError_ItemNotFound_HasValue()
        {
            var fakeSiteContext = SetFakeContext(WebDbName, WebsiteName);
            var pageItemArgs = Substitute.For<GetPageItemArgs>();
            var notFoundItem = new DbItem("404") { { "Title", "ItemNotFound" } };
            _db.Add(notFoundItem);

            using (new SiteContextSwitcher(fakeSiteContext))
            {
                Context.Database = _db.Database;
                var processor = new PageItemProcessorError(Substitute.For<BaseClient>());
                processor.Process(pageItemArgs);

                Assert.NotNull(Context.Item);
                Assert.NotNull(pageItemArgs.Result);
                Assert.NotNull(pageItemArgs.ProcessorItem);
                Assert.Equal(notFoundItem.Name, Context.Item.Name);
                Assert.Equal(notFoundItem.Name, pageItemArgs.ProcessorItem.Name);
                Assert.Equal(notFoundItem.Name, pageItemArgs.Result.Name);
            }
        }

        private static FakeSiteContext SetFakeContext(string databaseName, string websiteName)
        {
            return new FakeSiteContext(new StringDictionary
            {
                ["database"] = databaseName,
                ["name"] = websiteName,
                ["rootPath"] = RootPath
            });
        }
    }
}
