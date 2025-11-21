using BG.Feature.GenericPageGrid.Controllers;
using BG.Feature.GenericPageGrid.Model;
using BG.Feature.GenericPageGrid.Services;
using BG.Feature.GenericPageGrid.Tests.Helpers;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Sitecore.Collections;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Sites;
using System;
using Xunit;

namespace BG.Feature.GenericPageGrid.Tests.ControllersTests
{
    public class GenericPageGridControllerTests : IDisposable
    {
        Db _db { get; set; }

        public GenericPageGridControllerTests()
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
            // clean up code
            _db.Dispose();
        }

        [Fact]
        public void GetGrid_Default_ReturnsItems()
        {
            //arrange 
            ID sourceID = ID.NewID;
            var dbSourceField = new DbField("IsFirstTabActive", Templates.GenericPageGrid.Fields.Source)
            {
                Name = "SourceID",
                Value = sourceID.ToString()
            };
            var dbSourceRenderingItem = new DbItem("sourceRenderingItem", sourceID) { dbSourceField };
            _db.Add(dbSourceRenderingItem);
            var sourceRendering = _db.GetItem(dbSourceRenderingItem.ID);

            //substitutes
            var substituteGridService = Substitute.For<IGenericPageGridService>();
            substituteGridService.GetGridSource().Returns(sourceRendering);

            var gridController = new GenericPageGridController(substituteGridService);

            var result = gridController.Grid();

            Assert.NotNull(result);
        }

        [Fact]
        public void GetGrid_Default_EmptyResult()
        {
            ID sourceId = ID.NewID;

            var query = new GenericPageGridQuery
            {
                Page = 0,
                NoOfResults = 6,
                SourceItemID = sourceId
            };

            var substituteGridService = Substitute.For<IGenericPageGridService>();

            substituteGridService.SearchGridItems(query).Returns(new GenericPageGridResults());

            var gridController = new GenericPageGridController(substituteGridService);

            var siteContext = SetFakeContext();
            SetDictionaryStructure();
            using (new SiteContextSwitcher(siteContext))
            {

                var result = gridController.GetGrid(-2, 0);

                Assert.NotNull(result);
            }
        }

        [Fact]
        public void GetGrid_Default_ErrorResponse()
        {
            var substituteGridService = Substitute.For<IGenericPageGridService>();

            substituteGridService.SearchGridItems(Arg.Any<GenericPageGridQuery>()).Throws(new Exception());

            var gridController = new GenericPageGridController(substituteGridService);

            var siteContext = GenericPageGridHelper.SetFakeContext();
            GenericPageGridHelper.SetDictionaryStructure(_db);
            using (new SiteContextSwitcher(siteContext))
            {
                var result = gridController.GetGrid(0, 6);

                Assert.NotNull(result);
            }
        }

        private void SetDictionaryStructure()
        {
            var dbStructure =
                new DbItem("BGTenant", new ID())
                {
                    new DbItem("GroupWebsite", new ID())
                    {
                        new DbItem("Home", new ID())
                        {
                            new DbItem("Data", new ID())
                            {
                                new DbItem("Dictionary", new ID())
                            }
                        }
                    }
                };

            _db.Add(dbStructure);
        }

        private FakeSiteContext SetFakeContext()
        {
            return new FakeSiteContext(new StringDictionary()
            {
                ["rootPath"] = "/sitecore/content",
                ["database"] = "master",
                ["dictionaryPath"] = "/sitecore/content/BGTenant/GroupWebsite/Home/Data/Dictionary"
            });
        }

    }
}
