using BG.Feature.PageContent.Services;
using BG.Foundation.Dictionary.Helpers;
using NSubstitute;
using Sitecore;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.Mvc.Presentation;
using System;
using Xunit;

namespace BG.Feature.PageContent.Tests.ServicesTests
{
    public class DownloadContentCardServiceTests : IDisposable
    {
        private readonly Db _db;
        private readonly IDictionaryExtensions _substituteDictionary;
        private readonly DownloadContentCardService downloadContentCardService;

        // Will run before each test
        public DownloadContentCardServiceTests()
        {
            _db = new Db();
            _substituteDictionary = Substitute.For<IDictionaryExtensions>();
            downloadContentCardService = new DownloadContentCardService(_substituteDictionary);
        }
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            // clean up code
            if (!disposing || _db == null)
            {
                return;
            }
            _db.Dispose();
        }

        [Fact]
        public void GetDownloadCardsData_NoSource_ReturnsEmptyMessage()
        {
            const string emptyComponentMessage = "This is empty.Please add values";
            var dbItem = new DbItem("dataSource", ID.NewID);
            _db.Add(dbItem);
            var item = _db.GetItem(dbItem.ID);
            _substituteDictionary.Dictionary("/EmptyComponent", "EmptyComponent").ReturnsForAnyArgs(emptyComponentMessage);

            var result = downloadContentCardService.GetDownloadCardsData();

            Assert.Equal(emptyComponentMessage, result.EmptyComponentMessage);
        }

        [Fact]
        public void GetDownloadCardsData_Default_ReturnsNotNull()
        {
            const string emptyComponentMessage = "This is empty.Please add values";

            var dbItem = new DbItem("page", ID.NewID);
            var dbDatsource = new DbItem("datsourceItem", ID.NewID);
            _db.Add(dbItem);
            _db.Add(dbDatsource);

            var dsItem = _db.GetItem(dbDatsource.ID);
            var item = _db.GetItem(dbItem.ID);
            Context.Item = item;

            using (RenderingContext.EnterContext(new Rendering() { Item = dsItem, DataSource = dsItem.ID.ToString() }))
            {
                _substituteDictionary.Dictionary("/EmptyComponent", "EmptyComponent").ReturnsForAnyArgs(emptyComponentMessage);

                var result = downloadContentCardService.GetDownloadCardsData();

                Assert.NotNull(result.CardItem);
                Assert.Equal(dsItem.ID.ToString(), RenderingContext.CurrentOrNull.Rendering.DataSource);
            }
        }

        [Fact]
        public void GetDownloadCardsData_IsMhpProperty_ReturnsValues()
        {
            var brochureId = ID.NewID;
            var brochure2Id = ID.NewID;
            var dbBrochureItem = new DbItem("download1", brochureId);
            var dbBrochureItem2 = new DbItem("download2", brochure2Id);
            var dbItem = new DbItem("MhpProperty", ID.NewID, Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusPropertyPage)
            {
                new DbField("brochures",Foundation.BaseTemplates.Templates.MyHomePlusProperty.Fields.BrochureArticles)
                {
                    Value = $"{brochureId}|{brochure2Id}"
                }
            };
            _db.Add(dbItem);
            _db.Add(dbBrochureItem);
            _db.Add(dbBrochureItem2);
            var item = _db.GetItem(dbItem.ID);
            Context.Item = item;


            var result = downloadContentCardService.GetDownloadCardsData();
            Assert.NotNull(result);
            Assert.NotEmpty(result.DownloadCards);
        }
    }
}
