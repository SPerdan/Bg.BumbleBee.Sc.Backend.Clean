using BG.Feature.Developments.Controllers;
using BG.Feature.Developments.Models;
using BG.Feature.Developments.Services;
using BG.Feature.Developments.Tests.Helpers;
using BG.Foundation.JsonResults.Models.TableConfigurations;
using BG.Foundation.SessionManager.Services;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.Sites;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Web.Mvc;
using Xunit;

namespace BG.Feature.Developments.Tests.ControllersTests
{
    public class SavedFavoritePropertiesControllerTests : IDisposable
    {
        private readonly Db _db;
        private readonly ISavedFavoritePropertiesService _savedFavoritePropertiesService;
        private readonly ISessionManagerService _operationStatusService;

        public SavedFavoritePropertiesControllerTests()
        {
            _db = new Db();
            _savedFavoritePropertiesService = Substitute.For<ISavedFavoritePropertiesService>();
            _operationStatusService = Substitute.For<ISessionManagerService>();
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
        public void SavedFavoriteProperties_Default_ReturnsJsonSuccess()
        {
            // Arrange
            _savedFavoritePropertiesService.GetSavedFavoritePropertiesTableData(Arg.Any<string>()).Returns(new TableData<SavedFavoritePropertiesData>
            {
                Items = new List<SavedFavoritePropertiesData>()
            });
            var savedFavoritePropertiesController = new SavedFavoritePropertiesController(_savedFavoritePropertiesService, _operationStatusService);

            // Act
            var result = savedFavoritePropertiesController.SavedFavoriteProperties("development");
            var statusProperty = result.Data.GetType().GetProperty("Status", BindingFlags.Instance | BindingFlags.Public);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("success", statusProperty?.GetValue(result.Data));
        }

        [Fact]
        public void SavedFavoriteProperties_ServiceThrowsError_ReturnsJsonFailure()
        {
            // Arrange
            _savedFavoritePropertiesService.GetSavedFavoritePropertiesTableData(Arg.Any<string>()).Throws(new Exception());
            var savedFavoritePropertiesController = new SavedFavoritePropertiesController(_savedFavoritePropertiesService, _operationStatusService);

            // Act
            var siteContext = DevelopmentsHelper.SetFakeContext();
            DevelopmentsHelper.SetDictionaryStructure(_db);
            using (new SiteContextSwitcher(siteContext))
            {
                var result = savedFavoritePropertiesController.SavedFavoriteProperties("development");
                var statusProperty = result.Data.GetType()
                    .GetProperty("Status", BindingFlags.Instance | BindingFlags.Public);

                // Assert
                Assert.NotNull(result);
                Assert.Equal("failure", statusProperty?.GetValue(result.Data));
            }
        }

        [Fact]
        public void DeleteSavedFavoriteProperties_Default_ReturnsJsonSuccess()
        {
            // Arrange
            _operationStatusService.GetPositiveMessage().Returns("Your operation was successful");
            var savedFavoritePropertiesController = new SavedFavoritePropertiesController(_savedFavoritePropertiesService, _operationStatusService);

            // Act
            var result = savedFavoritePropertiesController.DeleteSavedFavoriteProperties(ID.NewID.ToString(), "development");
            var statusProperty = result.Data.GetType().GetProperty("Status", BindingFlags.Instance | BindingFlags.Public);
            var messageProperty = result.Data.GetType().GetProperty("Message", BindingFlags.Instance | BindingFlags.Public);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("success", statusProperty?.GetValue(result.Data));
            Assert.Equal("Your operation was successful", messageProperty?.GetValue(result.Data));
        }

        [Fact]
        public void DeleteSavedFavoriteProperties_Default_ReturnsJsonFailure()
        {
            // Arrange
            _operationStatusService.GetNegativeMessage().Returns("Your operation was not successful");
            _savedFavoritePropertiesService.When(fake => fake.DeleteFavoriteProperties(Arg.Any<string>(), Arg.Any<string>())).Do(call => throw new Exception());
            var savedFavoritePropertiesController = new SavedFavoritePropertiesController(_savedFavoritePropertiesService, _operationStatusService);

            // Act
            var siteContext = DevelopmentsHelper.SetFakeContext();
            DevelopmentsHelper.SetDictionaryStructure(_db);
            using (new SiteContextSwitcher(siteContext))
            {
                var result =
                    savedFavoritePropertiesController.DeleteSavedFavoriteProperties(ID.NewID.ToString(), "development");
                var statusProperty = result.Data.GetType()
                    .GetProperty("Status", BindingFlags.Instance | BindingFlags.Public);
                var messageProperty = result.Data.GetType()
                    .GetProperty("Message", BindingFlags.Instance | BindingFlags.Public);

                // Assert
                Assert.NotNull(result);
                Assert.Equal("failure", statusProperty?.GetValue(result.Data));
                Assert.Equal("Data could not be loaded. Please refresh your page or try again later.", messageProperty?.GetValue(result.Data));
            }
        }

        [Fact]
        public void SavedFavoritesProperty_Default_ReturnsViewResult()
        {
            //arrange
            var savedFavoritePropertiesController = new SavedFavoritePropertiesController(_savedFavoritePropertiesService, _operationStatusService);

            // act
            var result = savedFavoritePropertiesController.SavedFavoritePropertiesComponent();

            // assert
            Assert.IsType<ViewResult>(result);
        }
    }
}
