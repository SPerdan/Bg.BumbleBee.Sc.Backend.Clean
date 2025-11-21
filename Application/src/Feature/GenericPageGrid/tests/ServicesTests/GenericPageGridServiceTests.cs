using BG.Feature.GenericPageGrid.Model;
using BG.Feature.GenericPageGrid.Repositories;
using BG.Feature.GenericPageGrid.Services;
using BG.Feature.GenericPageGrid.Tests.Helpers;
using BG.Feature.GenericPageGrid.Tests.SearchBase;
using BG.Foundation.Dictionary.Helpers;
using NSubstitute;
using Sitecore;
using Sitecore.ContentSearch.Utilities;
using Sitecore.Data;
using Sitecore.Data.Items;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Sites;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Xunit;

namespace BG.Feature.GenericPageGrid.Tests.ServicesTests
{
    public class GenericPageGridServiceTests : IDisposable
    {
        private readonly Db _db;

        private DbItem DbContextItem { get; }
        private FakeSiteContext SiteContext { get; }

        private readonly IGenericPageGridRepository _substituteGridRepository;
        public GenericPageGridServiceTests()
        {
            _db = new Db();
            _db.Configuration.Settings["GenericPageGridRoot"] = "/Home";
            DbContextItem = GetContextItem();
            Context.Item = _db.GetItem(DbContextItem.ID);
            SiteContext = GenericPageGridHelper.SetFakeContext();

            _substituteGridRepository = Substitute.For<IGenericPageGridRepository>();
            var substituteDictionaryExtensions = Substitute.For<IDictionaryExtensions>();
            substituteDictionaryExtensions.Dictionary(Arg.Any<string>(), Arg.Any<string>()).Returns("Test");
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
        public void SearchGridItems_Default_ReturnsValues()
        {
            var dataSource = SetSourceRendering();
            var query = new GenericPageGridQuery
            {
                NoOfResults = 3,
                Page = 0,
                SourceItemID = dataSource.ID
            };

            var genericPageGridItem = new GenericPageGridItem
            {
                Date = DateTime.Now.ToString(CultureInfo.InvariantCulture),
                Description = "Lorem ipsum",
                Title = "Test"
            };

            var items = GetItems(dataSource.ID).ToList();

            _substituteGridRepository.GetGridItem(items.FirstOrDefault()).ReturnsForAnyArgs(genericPageGridItem);

            using (new SiteContextSwitcher(SiteContext))
            {
                var searchService = new TestableGenericPageGridService(_substituteGridRepository, items);
                var result = searchService.SearchGridItems(query);

                Assert.NotNull(result);
                Assert.Equal(genericPageGridItem, result.GenericGridItems[0]);
            }
        }

        [Fact]
        public void SearchGridItems_NoResults_ReturnsNull()
        {
            var dataSource = SetSourceRendering();
            var query = new GenericPageGridQuery
            {
                NoOfResults = 3,
                Page = 0,
                SourceItemID = dataSource.ID
            };

            var genericPageGridItem = new GenericPageGridItem
            {
                Date = DateTime.Now.ToString(CultureInfo.InvariantCulture),
                Description = "Lorem ipsum",
                Title = "Test"
            };

            var items = GetItems(dataSource.ID).ToList();

            _substituteGridRepository.GetGridItem(items.FirstOrDefault()).ReturnsForAnyArgs(genericPageGridItem);

            using (new SiteContextSwitcher(SiteContext))
            {
                var searchService = new TestableGenericPageGridService(_substituteGridRepository, new List<GenericGridPageSearchResultItem>());
                var result = searchService.SearchGridItems(query);

                Assert.Null(result);
            }
        }

        [Fact]
        public void GetGridSource_Default_ReturnsSourceItem()
        {
            //arrange
            var sourceRendering = SetSourceRendering();

            _substituteGridRepository.GetGridSource().Returns(sourceRendering);

            using (new SiteContextSwitcher(SiteContext))
            {
                var gridService = new GenericPageGridService(_substituteGridRepository);

                //Act
                var result = gridService.GetGridSource();

                // Assert
                Assert.NotNull(result);
                Assert.Equal(sourceRendering.ID, result.ID);
            }
        }

        [Fact]
        public void GetGridSource_Default_ReturnsNullSourceItemID()
        {
            using (new SiteContextSwitcher(SiteContext))
            {
                //Act
                var gridService = new GenericPageGridService(_substituteGridRepository);
                var result = gridService.GetGridSource();

                //Assert
                Assert.Null(result);
            }
        }

        private static IEnumerable<GenericGridPageSearchResultItem> GetItems(ID parentId)
        {
            return new List<GenericGridPageSearchResultItem>
            {
                new GenericGridPageSearchResultItem
                {
                    AllTemplates = new List<string>
                    {
                        IdHelper.NormalizeGuid(Foundation.BaseTemplates.Templates.BgWebsite.Page.ID)
                    },
                    Language = "en",
                    TemplateId = Foundation.BaseTemplates.Templates.BgWebsite.Page.ID,
                    IsLatestVersion = true,
                    Title = "test",
                    Description = "Lorem ipsum",
                    Date = DateTime.Now.AddDays(-7).ToString(CultureInfo.InvariantCulture),
                    UpdatedDate = DateTime.Now.ToString(CultureInfo.InvariantCulture),
                    Url = "dev.berkeley.local/my-item",
                    Parent = parentId
                }
            };
        }

        private Item SetSourceRendering()
        {
            var sourceId = ID.NewID;
            var dbSourceField = new DbField("IsFirstTabActive", Templates.GenericPageGrid.Fields.Source)
            {
                Name = "SourceID",
                Value = sourceId.ToString()
            };
            var dbSourceRenderingItem = new DbItem("sourceRenderingItem", sourceId) { dbSourceField };
            _db.Add(dbSourceRenderingItem);

            return _db.GetItem(dbSourceRenderingItem.ID);
        }

        private DbItem GetContextItem()
        {
            var dbContextItem = new DbItem("Home", new ID());
            _db.Add(dbContextItem);

            return dbContextItem;
        }
    }
}
