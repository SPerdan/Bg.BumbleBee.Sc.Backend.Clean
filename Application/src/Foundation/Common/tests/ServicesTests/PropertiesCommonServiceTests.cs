using BG.Foundation.Common.Services;
using NSubstitute;
using Sitecore.FakeDb;
using System;
using Xunit;
using Sitecore.Data;
using System.Collections.Generic;
using Sitecore.Data.Items;

namespace BG.Foundation.Common.Tests.ServicesTests
{
    public class PropertiesCommonServiceTests : IDisposable
    {
        private readonly Db _db;

        private const string PropertySiteCode = "A493";
        private const string PropertyPlotCode = "P0002";
        private readonly List<Item> _headerImageCarouselSlides;

        public PropertiesCommonServiceTests()
        {
            _db = new Db();
            _headerImageCarouselSlides = headerImageCarouselImageSlides();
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
        public void PropertiesCommonService_GetPropertyHeaderImageCarousel_ReturnsNotNull()
        {
            Assert.NotNull(_headerImageCarouselSlides);
        }

        [Fact]
        public void PropertiesCommonService_GetPropertyHeaderImageCarousel_HasSingleSlide()
        {
            Assert.Single(_headerImageCarouselSlides);
        }

        private List<Item> headerImageCarouselImageSlides()
        {
            var propertyPageId = new ID();
            _db.Add(CreatePropertyPage(propertyPageId));
            var propertyPage = _db.GetItem(propertyPageId);
            var imageSlides = GetImageSlides();
            var propertiesCommonService = Substitute.For<IPropertiesCommonService>();
            propertiesCommonService.GetPropertyHeader(Arg.Any<Item>()).ReturnsForAnyArgs(imageSlides);
            return propertiesCommonService.GetPropertyHeader(propertyPage);
        }

        private DbItem CreatePropertyPage(ID id)
        {
            return new DbItem("New Property Page", id, Templates.PropertyPage.ID)
            {
                new DbField("SiteCode", Templates.PropertyPage.Fields.SiteCode)
                {
                    Value = PropertySiteCode
                },
                new DbField("PlotCode", Templates.PropertyPage.Fields.PlotCode)
                {
                    Value = PropertyPlotCode
                }
            };
        }

        private List<Item> GetImageSlides()
        {
            var id = new ID();
            _db.Add(new DbItem("ImageCarouselSlide1", new ID(), Templates.ImageCarouselSlide.ID));
            var item = _db.GetItem(id);
            return new List<Item>() { item };
        }
    }
}
