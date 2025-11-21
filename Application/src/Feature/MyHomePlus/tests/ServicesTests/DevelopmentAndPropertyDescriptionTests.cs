using BG.Feature.MyHomePlus.Services;
using BG.Foundation.Dictionary.Helpers;
using NSubstitute;
using Sitecore;
using Sitecore.Data;
using Sitecore.FakeDb;
using System;
using Xunit;

namespace BG.Feature.MyHomePlus.Tests.ServicesTests
{
    public class DevelopmentAndPropertyDescriptionTests : IDisposable
    {
        private readonly Db _db;
        private readonly MhpDevelopmentAndPropertyDescriptionService mhpDevelopmentAndPropertyDescriptionService;
        private readonly IDictionaryExtensions _substituteDictionary;
        public DevelopmentAndPropertyDescriptionTests()
        {
            _db = new Db();
            _substituteDictionary = Substitute.For<IDictionaryExtensions>();
            mhpDevelopmentAndPropertyDescriptionService = new MhpDevelopmentAndPropertyDescriptionService(_substituteDictionary);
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
        public void GetDevelopmentAndPropertyDescriptionFields_Default_ReturnsValues()
        {
            var dbItem = new DbItem("SomeDevelopmentPage", ID.NewID)
            {
                new DbField(Templates.Pages.MyHomePlusDevelopmentPage.Fields.Address)
                {
                    Value = "Pxx 321"
                },
                new DbField(Foundation.BaseTemplates.Templates.Base.RichText)
                {
                    Value = "test1\ntest2"
                },
                new DbField(Foundation.BaseTemplates.Templates.Base.PageTitle)
                {
                    Value = "Title"
                }
            };
            _db.Add(dbItem);
            var item = _db.GetItem(dbItem.ID);
            Context.Item = item;

            var result = mhpDevelopmentAndPropertyDescriptionService
                .GetDevelopmentAndPropertyDescriptionFields();

            Assert.NotNull(result);
            Assert.Equal(result.Address, item[Templates.Pages.MyHomePlusDevelopmentPage.Fields.Address]);
        }

        [Fact]
        public void GetDevelopmentAndPropertyDescriptionFields_IsProperty_ReturnsValues()
        {

            var propertyId = ID.NewID;

            var dbDevelopmentItem = new DbItem("SomeDevelopmentPage", ID.NewID, Templates.Pages.MyHomePlusDevelopmentPage.ID)
            {
                new DbField(Templates.Pages.MyHomePlusDevelopmentPage.Fields.Address)
                {
                    Value = "Pxx 321"
                },
                new DbField(Foundation.BaseTemplates.Templates.Base.PageTitle)
                {
                    Value = "Title"
                },
                new DbItem("property-c222-2222-a111",propertyId,Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusPropertyPage)
                {
                    new DbField(Foundation.BaseTemplates.Templates.MyHomePlusProperty.Fields.MarketingNumber)
                    {
                        Value = "0005"
                    },
                    new DbField(Foundation.BaseTemplates.Templates.Base.RichText)
                    {
                        Value = "test1\ntest2"
                    }
                }
            };
            _db.Add(dbDevelopmentItem);
            Context.Item = _db.GetItem(propertyId);
            _substituteDictionary.Dictionary("/Property", "property").ReturnsForAnyArgs("property");
            var result = mhpDevelopmentAndPropertyDescriptionService
                .GetDevelopmentAndPropertyDescriptionFields();

            Assert.NotNull(result);
            Assert.Equal(propertyId, result.CurrentItem.ID);
        }
    }
}
