using BG.Feature.GenericPageGrid.Repositories;
using BG.Feature.GenericPageGrid.Tests.Helpers;
using BG.Foundation.Dictionary.Helpers;
using NSubstitute;
using Sitecore.Data;
using Sitecore.Data.Items;
using Sitecore.FakeDb;
using Sitecore.Mvc.Presentation;
using Sitecore.Sites;
using System;
using Xunit;

namespace BG.Feature.GenericPageGrid.Tests.RepositoriesTests
{
    public class GenericPageGridRepositoryTests : IDisposable
    {
        Db _db { get; set; }

        private Item GridItem { get; set; }
        GenericPageGridRepository _genericPageGridRepository { get; set; }
        public GenericPageGridRepositoryTests()
        {
            _db = new Db();

            var substituteDictionaryExtensions = Substitute.For<IDictionaryExtensions>();
            substituteDictionaryExtensions.Dictionary(Arg.Any<string>(), Arg.Any<string>()).Returns("Test");

            _genericPageGridRepository = new GenericPageGridRepository(substituteDictionaryExtensions);
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            // clean up code
            _db.Dispose();
        }

        [Fact]
        public void GetGridSource_Default_ReturnsSourceItem()
        {
            //arrange
            ID sourceID = ID.NewID;
            var dbSourceField = new DbField("IsFirstTabActive", Templates.GenericPageGrid.Fields.Source)
            {
                Name = "SourceID",
                Value = sourceID.ToString()
            };
            var dbSourceRenderingItem = new DbItem("sourceRenderingItem", ID.NewID) { dbSourceField };
            var dbSourceItem = new DbItem("sourceItem", sourceID);
            _db.Add(dbSourceRenderingItem);
            _db.Add(dbSourceItem);

            var sourceRendering = _db.GetItem(dbSourceRenderingItem.ID);
            var sourceItem = _db.GetItem(dbSourceItem.ID);

            // setup substitutes
            var substituteGenericPageGridRepository = Substitute.For<IGenericPageGridRepository>();
            substituteGenericPageGridRepository.GetGridSource().Returns(sourceRendering);

            using (RenderingContext.EnterContext(new Rendering { Item = sourceRendering }))
            {
                //Act
                var result = _genericPageGridRepository.GetGridSource();

                // Assert
                Assert.Equal(sourceItem.ID, result.ID);
            }
        }

        [Fact]
        public void GetGridSource_Default_ReturnsNullSourceItem()
        {
            //Act
            var result = _genericPageGridRepository.GetGridSource();

            //Assert
            Assert.Null(result);
        }

        [Fact]
        public void GetGridItem_Default_ReturnsItem()
        {
            var siteContext = GenericPageGridHelper.SetFakeContext();
            GridItem = GenericPageGridHelper.SetGridItem(_db);

            var gItem = _db.GetItem("/sitecore/content/inspiration");
            var gridSearchResultItem = GenericPageGridHelper.GetGridResultItem(gItem);


            using (new SiteContextSwitcher(siteContext))
            {
                //Act
                var result = _genericPageGridRepository.GetGridItem(gridSearchResultItem);

                //Assert
                Assert.NotNull(result);
            }
        }

        [Fact]
        public void GetGridItem_Default_ReturnsNull()
        {
            var siteContext = GenericPageGridHelper.SetFakeContext();

            var gItem = _db.GetItem("/sitecore/content/inspiration");
            var gridSearchResultItem = GenericPageGridHelper.GetGridResultItem(gItem);

            using (new SiteContextSwitcher(siteContext))
            {
                var result = _genericPageGridRepository.GetGridItem(gridSearchResultItem);

                Assert.Null(result);
            }
        }

        [Fact]
        public void GetImageUrl_Default_ReturnsImageUrl()
        {
            var siteContext = GenericPageGridHelper.SetFakeContext();
            GridItem = GenericPageGridHelper.SetGridItem(_db);

            using (new SiteContextSwitcher(siteContext))
            {
                using (new Sitecore.FakeDb.Resources.Media.FakeMediaProvider())
                {
                    var result = _genericPageGridRepository.GetImageUrl(GridItem);

                    Assert.Empty(result);
                }
            }
        }
    }
}
