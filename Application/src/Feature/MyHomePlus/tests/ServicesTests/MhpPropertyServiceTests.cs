using BG.Feature.MyHomePlus.Services;
using BG.Foundation.Dictionary.Helpers;
using NSubstitute;
using Sitecore.Data;
using Sitecore.FakeDb;
using System;
using Xunit;

namespace BG.Feature.MyHomePlus.Tests.ServicesTests
{
    public class MhpPropertyServiceTests : IDisposable
    {
        private readonly Db _db;
        private readonly IMhpPropertyService _propertyService;
        private readonly ID _mhpPropertyPageId = ID.NewID;
        private readonly ID _mhpDevelopmentPageId = ID.NewID;
        private readonly string _developmentName = "Jurassik Park";
        private readonly string _propertyName = "Property-0001-D001";
        private readonly string _marketingNumber = "0001";
        private readonly string _defaultBrowserTitle = "Berkeley Group";

        public MhpPropertyServiceTests()
        {
            _db = new Db();
            InitializeDb(_db);
            var dictionaryExtensions = Substitute.For<IDictionaryExtensions>();
            dictionaryExtensions.Dictionary("/MyHomePlusProperty/Property", "Property").Returns("Property");
            _propertyService = new MhpPropertyService(dictionaryExtensions);
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!disposing || _db == null)
            {
                return;
            }
            _db.Dispose();
        }

        [Fact]
        public void GetPropertyBrowserName_CustomValue()
        {
            var propertyPageItem = _db.GetItem(_mhpPropertyPageId);
            var title = _propertyService.GetPropertyBrowserName(propertyPageItem, _defaultBrowserTitle);

            Assert.False(string.IsNullOrEmpty(title));
            Assert.Equal($"Property {_marketingNumber}, {_developmentName}", title);
        }

        [Fact]
        public void GetPropertyBrowserName_DefaultValue()
        {
            var nonPropertyItem = _db.GetItem(_mhpDevelopmentPageId);
            var title = _propertyService.GetPropertyBrowserName(nonPropertyItem, _defaultBrowserTitle);

            Assert.False(string.IsNullOrEmpty(title));
            Assert.Equal(_defaultBrowserTitle, title);
        }

        [Fact]
        public void GetPropertyBrowserName_CustomValueWithoutDevelopmentName()
        {
            var developmentItem = _db.GetItem(_mhpDevelopmentPageId);
            developmentItem.Editing.BeginEdit();
            developmentItem[Templates.Pages.MyHomePlusDevelopmentPage.Fields.PageTitle] = string.Empty;
            developmentItem.Editing.EndEdit();
            var propertyItem = _db.GetItem(_mhpPropertyPageId);
            var title = _propertyService.GetPropertyBrowserName(propertyItem, _defaultBrowserTitle);

            Assert.False(string.IsNullOrEmpty(title));
            Assert.Equal($"Property {_marketingNumber}", title);
        }
        private void InitializeDb(Db db)
        {
            db.Add(
                new DbItem(_developmentName, _mhpDevelopmentPageId, Templates.Pages.MyHomePlusDevelopmentPage.ID)
                {
                    {Templates.Pages.MyHomePlusDevelopmentPage.Fields.PageTitle, _developmentName},
                    new DbItem(_propertyName, _mhpPropertyPageId, Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusPropertyPage)
                    {
                        {Foundation.BaseTemplates.Templates.MyHomePlusProperty.Fields.MarketingNumber, _marketingNumber}
                    }
                });
        }
    }
}
