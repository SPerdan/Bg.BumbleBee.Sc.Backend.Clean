using BG.Feature.PageContent.Services;
using BG.Foundation.Dictionary.Helpers;
using NSubstitute;
using Sitecore.FakeDb;
using System;
using Sitecore;
using Sitecore.Data;
using Sitecore.Mvc.Presentation;
using Xunit;

namespace BG.Feature.PageContent.Tests.ServicesTests
{
    public class StraplineServiceTests : IDisposable
    {
        private readonly Db _db;
        private readonly IDictionaryExtensions _substituteDictionary;
        private readonly StraplineService straplineService;

        // Will run before each test
        public StraplineServiceTests()
        {
            _db = new Db();
            _substituteDictionary = Substitute.For<IDictionaryExtensions>();
            straplineService = new StraplineService(_substituteDictionary);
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

        [Theory]
        [InlineData("")]
        [InlineData("some strapline text")]
        public void GetStraplineData_IsMhp_ReturnsValue(string testValue)
        {
            const string emptyComponentMessage = "This is empty.Please add values";
            var dbDatasource = new DbItem("Mhp", ID.NewID,
                Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusDevelopmentPage)
            {  new DbField(Foundation.BaseTemplates.Templates.Strapline.Fields.Title)
                {
                    Value = testValue
                },
                new DbField(Foundation.BaseTemplates.Templates.Strapline.Fields.Text)
                {
                    Value = testValue
                }
            };

            _db.Add(dbDatasource);

            var mhpItem = _db.GetItem(dbDatasource.ID);
            Context.Item = mhpItem;

            using (RenderingContext.EnterContext(new Rendering() { Item = mhpItem }))
            {
                _substituteDictionary.Dictionary("/EmptyComponent", "EmptyComponent").ReturnsForAnyArgs(emptyComponentMessage);
                var result = straplineService.GetStraplineData();

                if (string.IsNullOrWhiteSpace(testValue))
                {
                    Assert.Equal(emptyComponentMessage, result.EmptyComponentMessage);
                }
                else
                {
                    Assert.NotEmpty(result.Title);
                    Assert.NotEmpty(result.Text);
                }
               
            }
        }

        [Fact]
        public void GetStraplineData_PageWithFieldPresent_ReturnsValue()
        {
            var dbItem = new DbItem("DevelopmentPage", ID.NewID)
            {
                new DbField(Foundation.BaseTemplates.Templates.Strapline.Fields.Title)
                {
                    Value = "strapline title"
                }
            };
            _db.Add(dbItem);
            var item = _db.GetItem(dbItem.ID);
            Context.Item = item;

            var result = straplineService.GetStraplineData();

            Assert.NotEmpty(result.Title);
        }

        [Theory]
        [InlineData("")]
        [InlineData("strapline title")]
        public void GetStraplineData_WithDatasource_ReturnsValue(string testValue)
        {
            const string emptyComponentMessage = "This is empty.Please add values";
            var devId = ID.NewID;
            var dbItem = new DbItem("layoutPage", ID.NewID, Foundation.BaseTemplates.Templates.LayoutTheme.TemplateId)
            {
                new DbItem("devPage", devId)
            };

            var dbDatsource = new DbItem("datsourceItem", ID.NewID)
            {
                    new DbField(Foundation.BaseTemplates.Templates.Strapline.Fields.Title)
                    {
                        Value =testValue
                    }
            };

            _db.Add(dbItem);
            _db.Add(dbDatsource);
            var dsItem = _db.GetItem(dbDatsource.ID);
            var item = _db.GetItem(dbItem.ID);
            Context.Item = item;

            using (RenderingContext.EnterContext(new Rendering() { Item = dsItem }))
            {
                _substituteDictionary.Dictionary("/EmptyComponent", "EmptyComponent").ReturnsForAnyArgs(emptyComponentMessage);

                var result = straplineService.GetStraplineData();

                if (string.IsNullOrWhiteSpace(testValue))
                {
                    Assert.Equal(emptyComponentMessage, result.EmptyComponentMessage);
                }
                else
                {
                    Assert.NotEmpty(result.Title);
                }
            }
        }
    }
}
