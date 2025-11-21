using BG.Feature.MyHomePlus.Controllers;
using BG.Feature.MyHomePlus.Models.Upgrades;
using BG.Feature.MyHomePlus.Services;
using BG.Feature.MyHomePlus.Tests.Helpers;
using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels;
using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels.Upgrades;
using BG.Foundation.JsonResults.Models;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Sitecore;
using Sitecore.FakeDb;
using Sitecore.Sites;
using System;
using System.Collections.Generic;
using Xunit;

namespace BG.Feature.MyHomePlus.Tests.ControllersTests
{
    public class MhpUpgradesControllerTests : IDisposable
    {
        private readonly Db _db;
        private readonly MhpUpgradesController _mhpUpgradesController;
        private readonly IMhpUpgradesService _substituteUpgradesService;
        private const string Language = "en";
        private const string SiteCode = "D001";
        private const string PlotCode = "P001";

        public MhpUpgradesControllerTests()
        {
            _db = new Db();
            _substituteUpgradesService = Substitute.For<IMhpUpgradesService>();
            _mhpUpgradesController = new MhpUpgradesController(_substituteUpgradesService);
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
        public void GetUpgradesInfo_Default_ReturnsNotNull()
        {
            // arrange
            var model = new UpgradesInfo()
            {
                PlotCode = PlotCode,
                SiteCode = SiteCode,
                ConfirmButtonText = "confirm",
                Language = Language,
                PendingStatusText = "pending",
                RequestButtonText = "Request optional upgrades",
                ThankYouDescription = "thank you"
            };

            using (new SiteContextSwitcher(MhpHelper.SetFakeContext()))
            {
                Context.Site.SetDisplayMode(DisplayMode.Normal, DisplayModeDuration.Remember);
                Assert.True(Context.PageMode.IsNormal);

                _substituteUpgradesService.GetUpgradesInfo(new AdminPlusUpgradeParameters()).ReturnsForAnyArgs(model);

                // act
                var result = _mhpUpgradesController.Upgrades(new AdminPlusUpgradeParameters());

                //assert
                Assert.NotNull(result);
            }
        }

        [Fact]
        public void GetUpgrades_Default_ReturnsNotNull()
        {
            // arrange
            var model = new Upgrades()
            {
                Id = 12,
                Status = 1
            };

            _substituteUpgradesService.GetUpgrades(GetAdminPlusUpgradeParametersModel()).ReturnsForAnyArgs(model);

            // act
            var result = _mhpUpgradesController.UpgradesList(new AdminPlusUpgradeParameters());

            //assert
            Assert.NotNull(result);
        }

        [Fact]
        public void GetUpgrades_Default_ReturnsJsonFailure()
        {
            // arrange
            const string expectedStatus = "failure";
            _substituteUpgradesService.GetUpgrades(Arg.Any<AdminPlusUpgradeParameters>())
                .ThrowsForAnyArgs(new Exception());

            // act
            var siteContext = MhpHelper.SetFakeContext();
            MhpHelper.SetDictionaryStructure(_db);
            using (new SiteContextSwitcher(siteContext))
            {
                var result = _mhpUpgradesController.UpgradesList(new AdminPlusUpgradeParameters());

                //assert
                Assert.Null(((JsonResponseModel<object>)result.Data).Data);
                Assert.Equal(expectedStatus, ((JsonResponseModel<object>)result.Data).Status);
            }
        }

        [Fact]
        public void PostUpgrades_Default_ReturnsNotNull()
        {
            // arrange
            var bodyModel = new SetUpgrades()
            {
                CategorySetId = 12,
                UpgradeOptions = new List<SetUpgrade>()
            };

            var upgradesParameters = GetAdminPlusUpgradeParametersModel();

            var returnedModel = new AdminPlusStatus()
            {
                Success = true,
                Message = "success message"
            };

            _substituteUpgradesService
                    .SetAdminPlusUpgrades(bodyModel, upgradesParameters)
                    .ReturnsForAnyArgs(returnedModel);

            // act
            var result = _mhpUpgradesController.UpgradesList(bodyModel, upgradesParameters);

            //assert
            Assert.NotNull(result);
        }

        [Fact]
        public void PostUpgrades_Default_ReturnsJsonFailure()
        {
            // arrange
            const string expectedStatus = "failure";
            _substituteUpgradesService.SetAdminPlusUpgrades(Arg.Any<SetUpgrades>(),
                    Arg.Any<AdminPlusUpgradeParameters>())
                .ThrowsForAnyArgs(new Exception());

            // act
            var siteContext = MhpHelper.SetFakeContext();
            MhpHelper.SetDictionaryStructure(_db);
            using (new SiteContextSwitcher(siteContext))
            {
                var result = _mhpUpgradesController.UpgradesList(new SetUpgrades(), new AdminPlusUpgradeParameters());

                //assert
                Assert.Null(((JsonResponseModel<object>)result.Data).Data);
                Assert.Equal(expectedStatus, ((JsonResponseModel<object>)result.Data).Status);
            }
        }

        private static AdminPlusUpgradeParameters GetAdminPlusUpgradeParametersModel(string previewMode = "")
        {
            return new AdminPlusUpgradeParameters()
            {
                Language = Language,
                PageMode = previewMode,
                PlotCode = PlotCode,
                SetId = 12,
                SiteCode = SiteCode
            };
        }
    }
}
