using BG.Feature.PageContent.Controllers;
using BG.Feature.PageContent.Models;
using BG.Feature.PageContent.Services;
using BG.Feature.PageContent.Tests.Helpers;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Sitecore.FakeDb;
using Sitecore.Sites;
using System;
using System.Collections.Generic;
using Xunit;

namespace BG.Feature.PageContent.Tests.ControllersTests
{
    public class GenericNewsControllerTest : IDisposable
    {
        private readonly Db _db;

        public GenericNewsControllerTest()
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
            if (disposing)
            {
                _db?.Dispose();
            }
        }

        [Fact]
        public void GetGenericNews_Default_ResponseNotNull()
        {
            var genericNewsService = Substitute.For<IGenericNewsService>();
            genericNewsService.GetGenericNews("All", 9).Returns(new GenericNews());

            var genericNewsController = new GenericNewsController(genericNewsService);

            var result = genericNewsController.GetGenericNews("All", 9);

            Assert.NotNull(result);
        }

        [Fact]
        public void GetGenericNews_Default_ThrowsException()
        {
            var genericNewsService = Substitute.For<IGenericNewsService>();
            genericNewsService.GetGenericNews(null, 9).Throws(new Exception());

            var genericNewsController = new GenericNewsController(genericNewsService);

            var siteContext = PageContentHelper.SetFakeContext();
            PageContentHelper.SetDictionaryStructure(_db);
            using (new SiteContextSwitcher(siteContext))
            {
                var result = genericNewsController.GetGenericNews(null, 9);

                Assert.NotNull(result);
            }
        }

        [Fact]
        public void GetGenericNewsComponent_Default_ResponseNotNull()
        {
            // setup substitutes
            var genericNewsService = Substitute.For<IGenericNewsService>();
            genericNewsService.GetGenericNewsTags().Returns(new List<string>());

            var genericNewsController = new GenericNewsController(genericNewsService);

            // Act
            var result = genericNewsController.GetGenericNewsComponent();

            // Assert
            Assert.NotNull(result);
        }
    }
}
