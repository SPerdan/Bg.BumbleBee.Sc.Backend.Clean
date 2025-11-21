using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels;
using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels.Upgrades;
using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels.Upgrades.PostModels;
using BG.Foundation.ExternalWebAPI.Services;
using BG.Foundation.ExternalWebAPI.Tests.Helpers;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using System;
using System.Collections.Generic;
using Xunit;

namespace BG.Foundation.ExternalWebAPI.Tests.ServiceTests
{
    public class AdminPlusUpgradesServiceTests
    {
        private readonly AdminPlusUpgradesService _adminPlusUpgradesService;
        private readonly IMhpApiHandlerService _substituteMhpApiHandlerService;
        private const string UserEmail = "investor1@gmail.com";
        private const string SiteCode = "A430";
        private const string PlotCode = "P0002";
        private const string Language = "en";
        private const string Path = "/apiPath";
        private const string PreviewPath = "/apiPath/preview";

        public AdminPlusUpgradesServiceTests()
        {
            _substituteMhpApiHandlerService = Substitute.For<IMhpApiHandlerService>();
            _adminPlusUpgradesService = new AdminPlusUpgradesService(_substituteMhpApiHandlerService);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void GetUpgrades_Default_ReturnsResults(bool isPreview)
        {
            var mockedData = ExternalWebApiHelper.MockedAdminPlusUpgrades();

            _substituteMhpApiHandlerService
                .Get<AdminPlusUpgrades>(Arg.Any<string>(), Arg.Any<Dictionary<string, string>>())
                .ReturnsForAnyArgs(mockedData);

            var result = _adminPlusUpgradesService.GetUpgrades(UserEmail, GetAdminPlusUpgradeParametersModel(isPreview));

            // assert
            Assert.NotNull(result);
        }

        [Fact]
        public void GetUpgrades_Default_ReturnsNull()
        {
            // arrange
            _substituteMhpApiHandlerService.Get<AdminPlusUpgrades>(Arg.Any<string>(), Arg.Any<Dictionary<string, string>>())
                .ThrowsForAnyArgs(new Exception());
            // act
            var result = _adminPlusUpgradesService.GetUpgrades(UserEmail, GetAdminPlusUpgradeParametersModel());

            // assert
            Assert.Null(result.Success);
            Assert.Equal(0, result.Id);
            Assert.Empty(result.Upgrades);
        }


        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void SetOptionsAndChoices_Default_ReturnsResults(bool isPreview)
        {
            var statusMock = new AdminPlusStatus()
            {
                Message = "UpgradesUpdated",
                Success = true
            };
            AdminPlusStatus result ; 

            if (!isPreview)
            {
                _substituteMhpApiHandlerService.PostToAdminPlus<AdminPlusSetUpgrades>(Path, null)
                    .ReturnsForAnyArgs(statusMock);
               result = _adminPlusUpgradesService.SetUpgrades(new AdminPlusSetUpgrades
               {
                   CategorySetId = 1,
                   IsConfirmed = 0,
                   PlotCode = PlotCode,
                   Requests = "",
                   SiteCode = SiteCode,
                   SubmittedByCustomer = 1,
                   UserEmail = UserEmail
               });
            }
            else
            {
                _substituteMhpApiHandlerService.PostToAdminPlus<AdminPlusSetPreviewUpgrades>(PreviewPath, null)
                    .ReturnsForAnyArgs(statusMock);
                result = _adminPlusUpgradesService.SetUpgrades(new AdminPlusSetPreviewUpgrades()
                {
                    PlotCode = PlotCode,
                    SiteCode = SiteCode,
                    CategorySetId = 10,
                    Requests = ""
                });
            }
            Assert.True(result.Success);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void SetUpgrades_Default_ReturnsNull(bool isPreview)
        {
            // arrange
            AdminPlusStatus result;
            if (isPreview)
            {
                _substituteMhpApiHandlerService.PostToAdminPlus<AdminPlusSetPreviewUpgrades>(PreviewPath, null)
                    .ThrowsForAnyArgs(new Exception());
                var setUpgrades =  new AdminPlusSetPreviewUpgrades();
                
                // act
                result = _adminPlusUpgradesService.SetUpgrades(setUpgrades);
            }
            else
            {
                _substituteMhpApiHandlerService.PostToAdminPlus<AdminPlusSetUpgrades>(Path, null)
                    .ThrowsForAnyArgs(new Exception());
                var setUpgrades = new AdminPlusSetUpgrades();

                // act
                result = _adminPlusUpgradesService.SetUpgrades(setUpgrades);
            }

            // assert
            Assert.Null(result.Success);
        }

        private static AdminPlusUpgradeParameters GetAdminPlusUpgradeParametersModel(bool isPreview = false)
        {
            return new AdminPlusUpgradeParameters()
            {
                Language = Language,
                PageMode = isPreview ? Constants.PageMode.Preview : string.Empty,
                PlotCode = PlotCode, 
                SetId = 12,
                SiteCode = SiteCode
            };
        }
    }
}
