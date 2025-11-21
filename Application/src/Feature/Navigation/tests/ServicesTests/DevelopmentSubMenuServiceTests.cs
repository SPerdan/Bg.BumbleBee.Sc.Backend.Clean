using BG.Feature.Navigation.Repositories;
using BG.Feature.Navigation.Services;
using BG.Feature.Navigation.Tests.Helpers;
using NSubstitute;
using Sitecore;
using Sitecore.Data;
using Sitecore.FakeDb;
using System;
using Xunit;

namespace BG.Feature.Navigation.Tests.ServicesTests
{
    public class DevelopmentSubMenuServiceTests : IDisposable
    {
        private readonly INavigationRepository substituteNavigationRepository;
        Db _db { get; set; }

        // Will run before each test
        public DevelopmentSubMenuServiceTests()
        {
            substituteNavigationRepository = Substitute.For<INavigationRepository>();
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
        public void GetDevelopmentMenuModel_Default_ReturnsNotNull()
        {
            //Arrange
            var dbItem = new DbItem("Item", ID.NewID)
            {
                { FieldIDs.LayoutField, NavigationHelper.SetLayout(_db) }
            };
            _db.Add(dbItem);
            var item = _db.GetItem(dbItem.ID);

            var developmentSubMenuServiceTests = new DevelopmentSubMenuService(substituteNavigationRepository);

            //Act
            var result = developmentSubMenuServiceTests.GetDevelopmentMenuModel(item);

            //Assert
            Assert.NotNull(result);
        }
    }
}
