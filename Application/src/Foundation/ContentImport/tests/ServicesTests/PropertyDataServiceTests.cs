using BG.Foundation.ContentImport.Services;
using Sitecore.Data;
using Sitecore.FakeDb;
using System;
using Xunit;

namespace BG.Foundation.ContentImport.Tests.ServicesTests
{
    public class PropertyDataServiceTests : IDisposable
    {
        private readonly string _rootPath = "/sitecore/content";
        private readonly string _defaultDatabaseName = "master";
        private readonly PropertyDataService _propertyDataService;
        private readonly Db _db;

        public PropertyDataServiceTests()
        {
            _propertyDataService = new PropertyDataService();
            _db = new Db(_defaultDatabaseName);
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
                _db.Dispose();
            }
        }

        [Fact]
        public void GetItemByField_ReturnsValue()
        {
            _db.Add(new DbItem("Dynamic Development",
                ID.NewID,
                Templates.DynamicDevelopment.Id)
            {
                {"Development Id", "Test"}
            });

            var result = _propertyDataService.GetItemByField(
                _rootPath,
                Templates.DynamicDevelopment.Id,
                Templates.DynamicDevelopment.Fields.DevelopmentIdFieldName,
                "Test");

            Assert.NotNull(result);
        }

        [Fact]
        public void GetItemByName_ReturnsValue()
        {
            _db.Add(new DbItem("Dev 1", ID.NewID, Templates.DynamicDevelopment.Id));

            var result = _propertyDataService.GetItemByName(
                _rootPath, Templates.DynamicDevelopment.Id, "Dev 1");

            Assert.NotNull(result);
        }

        [Fact]
        public void BaseTemplate_NotNull()
        {
            Assert.NotNull(_propertyDataService.BaseTemplate);
        }
    }
}
