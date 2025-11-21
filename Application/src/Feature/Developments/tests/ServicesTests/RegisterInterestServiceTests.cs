using BG.Feature.Developments.Repositories;
using BG.Feature.Developments.Services;
using NSubstitute;
using Sitecore.Data;
using Sitecore.Data.Items;
using Sitecore.FakeDb;
using Sitecore.Layouts;
using System;
using System.Collections.Generic;
using Xunit;

namespace BG.Feature.Developments.Tests.ServicesTests
{
    public class RegisterInterestServiceTests : IDisposable
    {
        private Db _db { get; set; }

        private IDevelopmentsRepository _developmentsRepository { get; set; }

        public RegisterInterestServiceTests()
        {
            _db = new Db();
            _developmentsRepository = Substitute.For<IDevelopmentsRepository>();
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

        #region GetRegisterInterestForm tests

        [Fact]
        public void GetRegisterInterestForm_DefaultPhasePage_ReturnsDevelopmentRegisterInterest()
        {
            // Arrange
            var phaseDbItem = new DbItem("Phase Page Item", ID.NewID, Templates.Pages.PhasePage.ID);
            _db.Add(phaseDbItem);
            var developmentDbItem = new DbItem("Development Page Item", ID.NewID, Templates.Pages.DevelopmentPage.ID);
            _db.Add(developmentDbItem);
            var phasePage = _db.GetItem(phaseDbItem.ID);
            var developmentPage = _db.GetItem(developmentDbItem.ID);

            var renderingItem = new RenderingItem(developmentPage);
            var developmentRegisterInterestRendering = new RenderingReference(renderingItem);
            developmentRegisterInterestRendering.Settings.DataSource = ID.NewID.ToString();
            developmentRegisterInterestRendering.SetRendering(renderingItem.ID);
            _developmentsRepository.GetItem(Arg.Any<ID>()).Returns(x => developmentPage);
            _developmentsRepository.GetItemRendering(Arg.Any<Item>(), Arg.Any<ID>())
                .Returns(developmentRegisterInterestRendering);
            _developmentsRepository.GetItemRenderingsByPlaceholder(Arg.Any<Item>(), Arg.Any<string>())
                .Returns(new List<RenderingReference>() { developmentRegisterInterestRendering });

            var registerInterestService = new RegisterInterestService(_developmentsRepository);

            // Act
            using (new ContextItemSwitcher(phasePage))
            {
                var result = registerInterestService.GetRegisterInterestForm(string.Empty, string.Empty);

                // Assert
                Assert.NotNull(result);
                Assert.NotNull(result.ContainerDataSource);
                Assert.NotEmpty(result.FormDataSourceId);
                Assert.NotEmpty(result.FormRenderingId);
            }
        }

        [Fact]
        public void GetRegisterInterestForm_PhasePageWithNullDevelopmentPage_ReturnsEmptyRegisterInterest()
        {
            // Arrange
            var phaseDbItem = new DbItem("Phase Page Item", ID.NewID, Templates.Pages.PhasePage.ID);
            _db.Add(phaseDbItem);
            var developmentDbItem = new DbItem("Development Page Item", ID.NewID, Templates.Pages.DevelopmentPage.ID);
            _db.Add(developmentDbItem);
            var phasePage = _db.GetItem(phaseDbItem.ID);

            var registerInterestService = new RegisterInterestService(_developmentsRepository);

            // Act
            using (new ContextItemSwitcher(phasePage))
            {
                var result = registerInterestService.GetRegisterInterestForm(string.Empty, string.Empty);

                // Assert
                Assert.NotNull(result);
                Assert.Null(result.ContainerDataSource);
                Assert.Null(result.FormDataSourceId);
                Assert.Null(result.FormRenderingId);
            }
        }

        [Fact]
        public void GetRegisterInterestForm_PhasePageWithIncorrectDevelopmentPage_ReturnsEmptyRegisterInterest()
        {
            // Arrange
            var phaseDbItem = new DbItem("Phase Page Item", ID.NewID, Templates.Pages.PhasePage.ID);
            _db.Add(phaseDbItem);
            var developmentDbItem = new DbItem("Development Page Item", ID.NewID, Templates.Pages.PhasePage.ID);
            _db.Add(developmentDbItem);
            var phasePage = _db.GetItem(phaseDbItem.ID);
            var developmentPage = _db.GetItem(developmentDbItem.ID);

            _developmentsRepository.GetItem(Arg.Any<ID>()).Returns(x => developmentPage);

            var registerInterestService = new RegisterInterestService(_developmentsRepository);

            // Act
            using (new ContextItemSwitcher(phasePage))
            {
                var result = registerInterestService.GetRegisterInterestForm(string.Empty, string.Empty);

                // Assert
                Assert.NotNull(result);
                Assert.Null(result.ContainerDataSource);
                Assert.Null(result.FormDataSourceId);
                Assert.Null(result.FormRenderingId);
            }
        }

        [Fact]
        public void GetRegisterInterestForm_PhasePageWithDevelopmentWithoutRendering_ReturnsEmptyRegisterInterest()
        {
            // Arrange
            var phaseDbItem = new DbItem("Phase Page Item", ID.NewID, Templates.Pages.PhasePage.ID);
            _db.Add(phaseDbItem);
            var developmentDbItem = new DbItem("Development Page Item", ID.NewID, Templates.Pages.DevelopmentPage.ID);
            _db.Add(developmentDbItem);
            var phasePage = _db.GetItem(phaseDbItem.ID);
            var developmentPage = _db.GetItem(developmentDbItem.ID);

            _developmentsRepository.GetItem(Arg.Any<ID>()).Returns(x => developmentPage);

            var registerInterestService = new RegisterInterestService(_developmentsRepository);

            // Act
            using (new ContextItemSwitcher(phasePage))
            {
                var result = registerInterestService.GetRegisterInterestForm(string.Empty, string.Empty);

                // Assert
                Assert.NotNull(result);
                Assert.Null(result.ContainerDataSource);
                Assert.Null(result.FormDataSourceId);
                Assert.Null(result.FormRenderingId);
            }
        }

        [Fact]
        public void GetRegisterInterestForm_DefaultPropertyPage_ReturnsDevelopmentRegisterInterest()
        {
            // Arrange
            var developmentId = ID.NewID;
            var propertyDbItem = new DbItem("Property Page Item", ID.NewID, Templates.Pages.PropertyPage.ID);
            _db.Add(propertyDbItem);
            var developmentDbItem = new DbItem("Development Page Item", ID.NewID, Templates.Pages.DevelopmentPage.ID);
            _db.Add(developmentDbItem);
            var propertyPage = _db.GetItem(propertyDbItem.ID);
            var developmentPage = _db.GetItem(developmentDbItem.ID);

            var renderingItem = new RenderingItem(developmentPage);
            var developmentRegisterInterestRendering = new RenderingReference(renderingItem);
            developmentRegisterInterestRendering.Settings.DataSource = ID.NewID.ToString();
            developmentRegisterInterestRendering.SetRendering(renderingItem.ID);
            _developmentsRepository.GetItem(Arg.Any<ID>()).Returns(x => developmentPage);
            _developmentsRepository.GetItemRendering(Arg.Any<Item>(), Arg.Any<ID>())
                .Returns(developmentRegisterInterestRendering);
            _developmentsRepository.GetItemRenderingsByPlaceholder(Arg.Any<Item>(), Arg.Any<string>())
                .Returns(new List<RenderingReference>() { developmentRegisterInterestRendering });

            var registerInterestService = new RegisterInterestService(_developmentsRepository);

            // Act
            using (new ContextItemSwitcher(propertyPage))
            {
                var result = registerInterestService.GetRegisterInterestForm(developmentId.ToString(), string.Empty);

                // Assert
                Assert.NotNull(result);
                Assert.NotNull(result.ContainerDataSource);
                Assert.NotEmpty(result.FormDataSourceId);
                Assert.NotEmpty(result.FormRenderingId);
            }
        }

        [Fact]
        public void GetRegisterInterestForm_PropertyPageWithNullDevelopmentPage_ReturnsEmptyRegisterInterest()
        {
            // Arrange
            var developmentId = ID.NewID;
            var propertyDbItem = new DbItem("Property Page Item", ID.NewID, Templates.Pages.PropertyPage.ID);
            _db.Add(propertyDbItem);
            var developmentDbItem = new DbItem("Development Page Item", ID.NewID, Templates.Pages.DevelopmentPage.ID);
            _db.Add(developmentDbItem);
            var propertyPage = _db.GetItem(propertyDbItem.ID);

            var registerInterestService = new RegisterInterestService(_developmentsRepository);

            // Act
            using (new ContextItemSwitcher(propertyPage))
            {
                var result = registerInterestService.GetRegisterInterestForm(developmentId.ToString(), string.Empty);

                // Assert
                Assert.NotNull(result);
                Assert.Null(result.ContainerDataSource);
                Assert.Null(result.FormDataSourceId);
                Assert.Null(result.FormRenderingId);
            }
        }

        [Fact]
        public void GetRegisterInterestForm_PropertyPageWithIncorrectDevelopmentPage_ReturnsEmptyRegisterInterest()
        {
            // Arrange
            var developmentId = ID.NewID;
            var propertyDbItem = new DbItem("Property Page Item", ID.NewID, Templates.Pages.PropertyPage.ID);
            _db.Add(propertyDbItem);
            var developmentDbItem = new DbItem("Development Page Item", ID.NewID, Templates.Pages.PhasePage.ID);
            _db.Add(developmentDbItem);
            var propertyPage = _db.GetItem(propertyDbItem.ID);
            var developmentPage = _db.GetItem(developmentDbItem.ID);

            _developmentsRepository.GetItem(Arg.Any<ID>()).Returns(x => developmentPage);

            var registerInterestService = new RegisterInterestService(_developmentsRepository);

            // Act
            using (new ContextItemSwitcher(propertyPage))
            {
                var result = registerInterestService.GetRegisterInterestForm(developmentId.ToString(), string.Empty);

                // Assert
                Assert.NotNull(result);
                Assert.Null(result.ContainerDataSource);
                Assert.Null(result.FormDataSourceId);
                Assert.Null(result.FormRenderingId);
            }
        }

        [Fact]
        public void GetRegisterInterestForm_PropertyPageWithIncorrectDevelopmentId_ReturnsEmptyRegisterInterest()
        {
            // Arrange
            var propertyDbItem = new DbItem("Property Page Item", ID.NewID, Templates.Pages.PropertyPage.ID);
            _db.Add(propertyDbItem);
            var developmentDbItem = new DbItem("Development Page Item", ID.NewID, Templates.Pages.PhasePage.ID);
            _db.Add(developmentDbItem);
            var propertyPage = _db.GetItem(propertyDbItem.ID);
            var developmentPage = _db.GetItem(developmentDbItem.ID);

            _developmentsRepository.GetItem(Arg.Any<ID>()).Returns(x => developmentPage);

            var registerInterestService = new RegisterInterestService(_developmentsRepository);
            // Act
            using (new ContextItemSwitcher(propertyPage))
            {
                var result = registerInterestService.GetRegisterInterestForm(string.Empty, string.Empty);

                // Assert
                Assert.NotNull(result);
                Assert.Null(result.ContainerDataSource);
                Assert.Null(result.FormDataSourceId);
                Assert.Null(result.FormRenderingId);
            }
        }

        #endregion
    }
}
