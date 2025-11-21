using BG.Feature.MyHomePlus.Models.Upgrades;
using BG.Feature.MyHomePlus.Repositories;
using BG.Feature.MyHomePlus.Services;
using BG.Feature.MyHomePlus.Tests.Helpers;
using BG.Foundation.Common.Services;
using BG.Foundation.Dictionary.Helpers;
using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels;
using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels.Upgrades;
using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels.Upgrades.PostModels;
using BG.Foundation.ExternalWebAPI.Services;
using NSubstitute;
using Sitecore;
using Sitecore.Data;
using Sitecore.Data.Items;
using Sitecore.FakeDb;
using Sitecore.Sites;
using System;
using System.Collections.Generic;
using Xunit;

namespace BG.Feature.MyHomePlus.Tests.ServicesTests
{
    public class MhpUpgradesServiceTests : IDisposable
    {
        private readonly Db _db;
        private readonly IDictionaryExtensions _substituteDictionaryExtensions;
        private readonly IAdminPlusUpgradesService _substituteAdminPlusUpgradesService;
        private readonly IMhpDevelopmentService _substituteMhpDevelopmentService;
        private readonly IMhpRepository _substituteMhpRepository;
        private readonly MhpUpgradesService _mhpUpgradesService;
        private const string PropertySiteCode = "D001";
        private const string PropertyPlotCode = "P0001";
        private const string Language = "en";
        private const string UserEmail = "a@a.com";

        public MhpUpgradesServiceTests()
        {
            _db = new Db();
            _substituteDictionaryExtensions = Substitute.For<IDictionaryExtensions>();
            _substituteAdminPlusUpgradesService = Substitute.For<IAdminPlusUpgradesService>();
            _substituteMhpDevelopmentService = Substitute.For<IMhpDevelopmentService>();
            _substituteMhpRepository = Substitute.For<IMhpRepository>();

            _mhpUpgradesService = new MhpUpgradesService(_substituteMhpRepository, _substituteDictionaryExtensions,
                _substituteAdminPlusUpgradesService, _substituteMhpDevelopmentService);

            _db.Configuration.Settings[Foundation.ExternalWebAPI.Constants.AdminPlusSettings.MhpUpgradesApi] = "api/upgrades";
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
        public void GetUpgradesInfo_Default_ReturnsNotNull()
        {
            //arrange
            var qs = $"{PropertySiteCode}&{PropertyPlotCode}";
            MhpHelper.SetFakeHttpContext(qs);
            var upgradeItem = GetUpgradeItemWithFields(_db);

            using (new SiteContextSwitcher(MhpHelper.SetFakeContext(Language)))
            {
                Context.Item = upgradeItem;
                Context.Site.SetDisplayMode(DisplayMode.Normal, DisplayModeDuration.Remember);
                Assert.True(!Context.PageMode.IsExperienceEditor);

                // act
                var result = _mhpUpgradesService.GetUpgradesInfo(new AdminPlusUpgradeParameters());

                // assert
                Assert.NotNull(result);
            }
        }

        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        public void GetUpgrades_Default_ReturnsNotNull(int statusId)
        {
            //arrange
            var adminPlusUpgrades = new AdminPlusUpgrades();
            switch (statusId)
            {
                case 0:
                    adminPlusUpgrades = GetAdminPlusUpgrades(0);
                    break;
                case 1:
                    adminPlusUpgrades = GetAdminPlusUpgrades(1);
                    break;
            }

            _substituteMhpRepository.GetUserEmail().ReturnsForAnyArgs(UserEmail);
            _substituteAdminPlusUpgradesService.GetUpgrades(UserEmail, GetAdminPlusUpgradeParametersModel())
                .ReturnsForAnyArgs(adminPlusUpgrades);

            _substituteDictionaryExtensions.Dictionary("/MhpUpgrades/Buttons/ConfirmSelections", "ConfirmSelections").ReturnsForAnyArgs("ConfirmSelections");
            _substituteDictionaryExtensions.Dictionary("/MhpUpgrades/Buttons/Request", "Request").ReturnsForAnyArgs("Request");
            _substituteDictionaryExtensions.Dictionary("/MhpUpgrades/Buttons/Tooltips/ConfirmSelections", "ConfirmSelections").ReturnsForAnyArgs("ConfirmSelections");
            _substituteDictionaryExtensions.Dictionary("/MhpUpgrades/Buttons/Tooltips/Request", "Request").ReturnsForAnyArgs("Request");

            //act
            var result = _mhpUpgradesService.GetUpgrades(GetAdminPlusUpgradeParametersModel());

            //assert
            Assert.NotNull(result);
        }

        [Fact]
        public void GetUpgrades_Default_ReturnsFailure()
        {
            //arrange
            var adminPlusUpgrades = GetAdminPlusUpgrades(1, false, "error");

            _substituteMhpRepository.GetUserEmail().ReturnsForAnyArgs(UserEmail);
            _substituteAdminPlusUpgradesService.GetUpgrades(UserEmail, new AdminPlusUpgradeParameters())
                .ReturnsForAnyArgs(adminPlusUpgrades);

            _substituteDictionaryExtensions.Dictionary("/ErrorReceivingJson",
                "Data could not be loaded. Please refresh your page or try again later.").ReturnsForAnyArgs("error");

            //act
            var result = _mhpUpgradesService.GetUpgrades(new AdminPlusUpgradeParameters());

            //assert
            Assert.NotNull(result);
            Assert.False(result.Success);
            Assert.Equal("error", result.Message);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void SetAdminPlusUpgrades_Default_ReturnsStatus(bool isSuccess)
        {
            //arrange
            _substituteMhpRepository.GetUserEmail().ReturnsForAnyArgs(UserEmail);
            _substituteDictionaryExtensions.Dictionary("/ErrorReceivingJson",
                    "Data could not be loaded. Please refresh your page or try again later.")
                .ReturnsForAnyArgs(isSuccess ? "success" : "error");

            var adminPlusStatus = new AdminPlusStatus()
            {
                Message = isSuccess ? "success" : "error",
                Success = isSuccess
            };

            _substituteAdminPlusUpgradesService.SetUpgrades(new AdminPlusSetUpgrades())
                .ReturnsForAnyArgs(adminPlusStatus);
            //act
            var result = _mhpUpgradesService.SetAdminPlusUpgrades(new SetUpgrades(), new AdminPlusUpgradeParameters());

            //assert
            Assert.NotNull(result);
            if (isSuccess)
            {
                Assert.True(result.Success);
                Assert.Equal("success", result.Message);
            }
            else
            {
                Assert.False(result.Success);
                Assert.Equal("error", result.Message);
            }
        }

        [Fact]
        public void SetAdminPlusUpgrades_PreviewMode_ReturnsStatus()
        {
            //arrange
            _substituteMhpRepository.GetUserEmail().ReturnsForAnyArgs(UserEmail);
            _substituteDictionaryExtensions.Dictionary("/ErrorReceivingJson",
                    "Data could not be loaded. Please refresh your page or try again later.")
                .ReturnsForAnyArgs("success");

            var adminPlusStatus = new AdminPlusStatus()
            {
                Message = "success",
                Success = true
            };

            var upgradeParameters = GetAdminPlusUpgradeParametersModel(Constants.PageMode.PreviewPageMode);

            _substituteAdminPlusUpgradesService.SetUpgrades(Arg.Any<AdminPlusSetPreviewUpgrades>())
                .ReturnsForAnyArgs(adminPlusStatus);
            //act
            var result = _mhpUpgradesService.SetAdminPlusUpgrades(AdminPlusSetUpgradesModel(), upgradeParameters);

            //assert
            Assert.NotNull(result);
            Assert.True(result.Success);
            Assert.Equal("success", result.Message);
        }

        #region private methods
        private static Item GetUpgradeItemWithFields(Db db)
        {
            var dbOptions = new DbItem("options", ID.NewID)
            {
                new DbField("UpgradesTitle",Templates.Upgrades.Fields.UpgradesTitle){ Value = "UpgradesTitle"},
                new DbField("UpgradesDescription",Templates.Upgrades.Fields.UpgradesDescription){ Value = "UpgradesDescription"},
                new DbField("UpgradesDescriptionNonInteractive",Templates.Upgrades.Fields.UpgradesDescriptionNonInteractive){ Value = "UpgradesDescriptionNonInteractive"},
                new DbField("SelectUpgradesTitle",Templates.Upgrades.Fields.SelectUpgradesTitle){ Value = "SelectUpgradesTitle"},
                new DbField("SelectUpgradesDescription",Templates.Upgrades.Fields.SelectUpgradesDescription){ Value = "SelectUpgradesDescription"},
                new DbField("SelectUpgradesDescriptionNonInteractive",Templates.Upgrades.Fields.SelectUpgradesDescriptionNonInteractive){ Value = "SelectUpgradesDescriptionNonInteractive"},
                new DbField("SelectOptionsText",Templates.Upgrades.Fields.SelectOptionsText){ Value = "SelectOptionsText"},
                new DbField("SelectOptionsTextNonInteractive",Templates.Upgrades.Fields.SelectOptionsTextNonInteractive){ Value = "SelectOptionsTextNonInteractive"},
                new DbField("ConfirmSelectionDescription",Templates.Upgrades.Fields.ConfirmSelectionDescription){ Value = "ConfirmSelectionDescription"},
                new DbField("SelectedOptionText",Templates.Upgrades.Fields.SelectedOptionText){ Value = "SelectedOptionText"},
                new DbField("SelectedOptionTextNonInteractive",Templates.Upgrades.Fields.SelectedOptionTextNonInteractive){ Value = "SelectedOptionTextNonInteractive"},
                new DbField("ThankYouDescription",Templates.Upgrades.Fields.ThankYouDescription){ Value = "ThankYouDescription"},
                new DbField("ThankYouPageImage",Templates.Upgrades.Fields.ThankYouPageImage){ Value = "ThankYouPageImage"},
                new DbField("ErrorMessageNoSelection",Templates.Upgrades.Fields.ErrorMessageNoSelection){ Value = "ErrorMessageNoSelection"}
            };
            db.Add(dbOptions);
            return db.GetItem(dbOptions.ID);
        }

        private static AdminPlusUpgrades GetAdminPlusUpgrades(int adminPlusStatus, bool isSuccess = true, string message = "success")
        {
            var statusText = adminPlusStatus == 0 ? Constants.Upgrades.StatusPending : Constants.Upgrades.StatusConfirmed;
            var adminPlusOptions = new AdminPlusUpgrades()
            {
                Id = 1,
                Status = adminPlusStatus,
                Message = message,
                Success = isSuccess,
                Upgrades = GetAdminPlusUpgrades(statusText)
            };

            return adminPlusOptions;
        }

        private static List<AdminPlusUpgrade> GetAdminPlusUpgrades(string statusText = "")
        {
            var list = new List<AdminPlusUpgrade>();
            var options = new List<AdminPlusUpgradeOption>();
            var option1 = new AdminPlusUpgradeOption()
            {
                Id = 112,
                Image = "",
                Selected = true,
                Text = "some text",
                Title = "some title",
                Status = "1",
                Price = "100",
                ShowPOA = 1

            };
            options.Add(option1);

            var upgrade = new AdminPlusUpgrade()
            {
                Id = 10,
                CurrencySymbol = "$",
                HasMultipleOptions = 0,
                Image = "",
                Selected = true,
                Status = statusText,
                Text = "text",
                Title = "title",
                UpgradeOptions = options
            };

            list.Add(upgrade);

            return list;
        }

        private static SetUpgrades AdminPlusSetUpgradesModel()
        {
            return new SetUpgrades()
            {
                CategorySetId = 12,
                UpgradeOptions = SetUpgradesList()
            };
        }

        private static List<SetUpgrade> SetUpgradesList()
        {
            var list = new List<SetUpgrade>();

            var upgrade = new SetUpgrade()
            {
                CategoryId = 1,
                OptionId = 10
            };
            list.Add(upgrade);

            var upgrade2 = new SetUpgrade()
            {
                CategoryId = 2,
                OptionId = 20
            };
            list.Add(upgrade2);

            return list;
        }

        private static AdminPlusUpgradeParameters GetAdminPlusUpgradeParametersModel(string previewMode = "")
        {
            return new AdminPlusUpgradeParameters()
            {
                Language = Language,
                PageMode = previewMode,
                PlotCode = PropertyPlotCode,
                SetId = 12,
                SiteCode = PropertySiteCode
            };
        }
        #endregion
    }
}