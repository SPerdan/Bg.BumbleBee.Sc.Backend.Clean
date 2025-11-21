using BG.Feature.Developments.Repositories;
using BG.Feature.Developments.Services;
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
    public class PropertySubMenuServiceTests : IDisposable
    {
        private readonly INavigationRepository substituteNavigationRepository;
        private readonly IDevelopmentsRepository substituteDevelopmentRepository;
        private readonly IPropertiesService _propertiesService;
        Db _db { get; set; }

        // Will run before each test
        public PropertySubMenuServiceTests()
        {
            substituteNavigationRepository = Substitute.For<INavigationRepository>();
            substituteDevelopmentRepository = Substitute.For<IDevelopmentsRepository>();
            _propertiesService = Substitute.For<IPropertiesService>();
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
        public void GetPhaseMenuModel_Default_ReturnsNotNull()
        {
            //Arrange
            var dbItem = new DbItem("Item", ID.NewID)
            {
                { FieldIDs.LayoutField, NavigationHelper.SetLayout(_db) }
            };
            _db.Add(dbItem);
            var item = _db.GetItem(dbItem.ID);

            substituteDevelopmentRepository.GetItem(Arg.Any<ID>()).Returns(x => null); 
            
            var propertySubMenuServiceTests = new PropertySubMenuService(substituteNavigationRepository, substituteDevelopmentRepository, _propertiesService);

            //Act
            var result = propertySubMenuServiceTests.GetPropertyMenuModel(item.ID.ToString(), ID.NewID);

            //Assert
            Assert.NotNull(result);
        }
    }
}
