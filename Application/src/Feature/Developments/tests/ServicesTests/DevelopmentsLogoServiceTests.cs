using BG.Feature.Developments.Services;
using Sitecore;
using Sitecore.Data;
using Sitecore.Data.Items;
using Sitecore.FakeDb;
using System;
using Xunit;

namespace BG.Feature.Developments.Tests.ServicesTests
{
    public class DevelopmentsLogoServiceTests : IDisposable
    {
        Db _db { get; set; }

        public DevelopmentsLogoServiceTests()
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
        public void GetLogo_Default_ReturnsPhaseLogo()
        {
            // Arrange
            var phaseItem = PhaseWithoutLogoPageItem();

            var logoService = new DevelopmentLogoService();

            Context.Item = phaseItem;

            // Act
            var result = logoService.GetLogo(string.Empty);

            //Assert
            Assert.NotNull(result);
        }

        [Fact]
        public void GetLogo_Default_ReturnsPhaseSpecificLogo()
        {
            // Arrange
            var phaseItem = PhaseWithLogoPageItem();

            var logoService = new DevelopmentLogoService();

            Context.Item = phaseItem;

            // Act
            var result = logoService.GetLogo(string.Empty);

            //Assert
            Assert.NotNull(result);
        }

        [Fact]
        public void GetLogo_Default_ReturnsDevelopmentLogo()
        {
            // Arrange
            var developmentItem = DevelopmentPageItem();

            var logoService = new DevelopmentLogoService();

            Context.Item = developmentItem;

            // Act
            var result = logoService.GetLogo(string.Empty);

            //Assert
            Assert.NotNull(result);
        }

        [Fact]
        public void GetLogo_Default_ReturnsPropertyLogo()
        {
            // Arrange
            var dbPropertyItem = new DbItem("Property Item", ID.NewID, ID.NewID);
            _db.Add(dbPropertyItem);

            var developmentItem = DevelopmentPageItem();
            var propertyItem = _db.GetItem(dbPropertyItem.ID);

            var logoService = new DevelopmentLogoService();

            Context.Item = propertyItem;

            // Act
            var result = logoService.GetLogo(developmentItem.ID.ToString());

            //Assert
            Assert.NotNull(result);
        }

        private Item DevelopmentPageItem()
        {
            var dbImageField = new DbField("DevelopmentLogo", Templates.DevelopmentLogo.Fields.DevelopmentLogo)
            {
                Type = "ImageField",
                Value = "https://cdn.berkeleygroup.co.uk/showmedia.cfm?iMediaID=3693&sMediaSubType=image1&resolution=1920&dpr=1"
            };
            var dbLinkField = new DbLinkField("DevelopmentsLogoLink")
            {
                Url = "/development1",
            };

            var developmentId = ID.NewID;

            var dbDevelopmentItem = new DbItem("Development Item", developmentId, Templates.Pages.DevelopmentPage.ID)
            {
                dbImageField, dbLinkField,
            };
            _db.Add(dbDevelopmentItem);

            var developmentItem = _db.GetItem(dbDevelopmentItem.ID);
            return developmentItem;
        }

        private Item PhaseWithoutLogoPageItem()
        {
            var dbLinkField = new DbLinkField("DevelopmentsLogoLink")
            {
                Url = "/phase1",
            };

            var phaseId = ID.NewID;

            var dbPhaseItem = new DbItem("Phase Item", phaseId, Templates.Pages.PhasePage.ID)
            {
                dbLinkField,
            };
            _db.Add(dbPhaseItem);

            var phaseItem = _db.GetItem(dbPhaseItem.ID);
            return phaseItem;
        }

        private Item PhaseWithLogoPageItem()
        {
            var dbImageField = new DbField("DevelopmentLogo", Templates.DevelopmentLogo.Fields.DevelopmentLogo)
            {
                Type = "ImageField",
                Value = "https://cdn.berkeleygroup.co.uk/showmedia.cfm?iMediaID=3693&sMediaSubType=image1&resolution=1920&dpr=1"
            };
            var dbLinkField = new DbLinkField("DevelopmentsLogoLink")
            {
                Url = "/phase1",
            };

            var phaseId = ID.NewID;

            var dbPhaseItem = new DbItem("Phase Item", phaseId, Templates.Pages.PhasePage.ID)
            {
                dbImageField, dbLinkField,
            };
            _db.Add(dbPhaseItem);

            var phaseItem = _db.GetItem(dbPhaseItem.ID);
            return phaseItem;
        }
    }
}
