using BG.Feature.MyHomePlus.Controllers;
using BG.Feature.MyHomePlus.Models.ConstructionProgress;
using BG.Feature.MyHomePlus.Services;
using BG.Feature.MyHomePlus.Tests.Helpers;
using BG.Foundation.JsonResults.Models;
using BG.Foundation.JsonResults.Models.TableConfigurations;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.Sites;
using System;
using System.Collections.Generic;
using Xunit;

namespace BG.Feature.MyHomePlus.Tests.ControllersTests
{
    public class MhpConstructionProgressControllerTests : IDisposable
    {
        private readonly Db _db;
        private readonly IMhpConstructionProgressService _substituteConstructionProgressService;
        
        public MhpConstructionProgressControllerTests()
        {
            _db = new Db();
            _substituteConstructionProgressService = Substitute.For<IMhpConstructionProgressService>();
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
        public void GetConstructionProgress_Default_ReturnsValue()
        {
            _substituteConstructionProgressService.GetFilterValues().Returns(new ConstructionProgressFilters());

            var controller = new MhpConstructionProgressController(_substituteConstructionProgressService);
            var result = controller.GetConstructionProgress();

            Assert.NotNull(result);
        }

        [Fact]
        public void Articles_Default_ReturnsValues()
        {
            var siteContext = MhpHelper.SetFakeContext();
            MhpHelper.SetDictionaryStructure(_db);
            using (new SiteContextSwitcher(siteContext))
            {
                var cpId = ID.NewID.ToString();
                var constructionProgressArticleResults = new TableData<ConstructionProgressArticle>
                {
                    Configuration = new TableConfig(),
                    Items = new List<ConstructionProgressArticle>()
                };

                _substituteConstructionProgressService.GetArticles(1, "2021", 3, cpId).ReturnsForAnyArgs(constructionProgressArticleResults);

                var controller = new MhpConstructionProgressController(_substituteConstructionProgressService);

                var result = controller.Articles(1, "2021", 3, cpId);

                Assert.NotNull(result);
            }
        }

        [Fact]
        public void Articles_ThrowsException_ReturnsValue()
        {
            var cpId = ID.NewID.ToString();
            _substituteConstructionProgressService.GetArticles(1, "2021", 3, cpId).Throws(new Exception());

            var controller = new MhpConstructionProgressController(_substituteConstructionProgressService);
            var siteContext = MhpHelper.SetFakeContext();
            MhpHelper.SetDictionaryStructure(_db);
            using (new SiteContextSwitcher(siteContext))
            {
                var result = controller.Articles(1, "2021", 3, cpId);

                Assert.NotNull(result);
            }
        }

        [Fact]
        public void Articles_IncorrectCpId_NoValue()
        {
            var controller = new MhpConstructionProgressController(_substituteConstructionProgressService);
            var siteContext = MhpHelper.SetFakeContext();
            MhpHelper.SetDictionaryStructure(_db);
            using (new SiteContextSwitcher(siteContext))
            {
                var result = controller.Articles(1, "2021", 3, "incorrect id");

                Assert.NotNull(result);
                Assert.Equal("failure", ((JsonResponseModel<object>) result.Data).Status);
            }
        }
    }
}
