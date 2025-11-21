using BG.Feature.MyHomePlus.Models.Upgrades;
using BG.Feature.MyHomePlus.Repositories;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.Common.Services;
using BG.Foundation.Dictionary.Helpers;
using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels;
using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels.Upgrades;
using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels.Upgrades.PostModels;
using BG.Foundation.ExternalWebAPI.Services;
using BG.Foundation.QueryStringsManager.Utils;
using Newtonsoft.Json;
using Sitecore;
using System.Collections.Generic;
using System.Linq;
using Convert = System.Convert;

namespace BG.Feature.MyHomePlus.Services
{
    public class MhpUpgradesService : IMhpUpgradesService
    {
        private readonly IMhpRepository _mhpRepository;
        private readonly IDictionaryExtensions _dictionaryExtensions;
        private readonly IAdminPlusUpgradesService _adminUpgradesService;
        private readonly IMhpDevelopmentService _mhpDevelopmentService;

        public MhpUpgradesService(IMhpRepository mhpRepository, IDictionaryExtensions dictionaryExtensions,
            IAdminPlusUpgradesService adminPlusUpgradesService, IMhpDevelopmentService mhpDevelopmentService)
        {
            _mhpRepository = mhpRepository;
            _dictionaryExtensions = dictionaryExtensions;
            _adminUpgradesService = adminPlusUpgradesService;
            _mhpDevelopmentService = mhpDevelopmentService;
        }

        public UpgradesInfo GetUpgradesInfo(AdminPlusUpgradeParameters upgradeParameters)
        {
            var model = new UpgradesInfo();

            model.SiteCode = QueryStringsHelper.RequestQueryString(WebsiteQueryStrings.SiteCode.Description())
                .RemoveSpecialCharacters(true);
            model.PlotCode = QueryStringsHelper.RequestQueryString(WebsiteQueryStrings.PlotCode.Description())
                .RemoveSpecialCharacters(true);
            model.Language = Context.Item != null ? ItemExtensions.GetItemCurrentLanguage(Context.Item) : Context.Site.SiteInfo.Language;
            model.PendingStatusText = _dictionaryExtensions.Dictionary("/MhpUpgrades/PendingStatus", "pending");
            model.ConfirmButtonText =
                _dictionaryExtensions.Dictionary("/MhpUpgrades/Buttons/ConfirmSelection", "Confirm selections");
            model.RequestButtonText =
                _dictionaryExtensions.Dictionary("/MhpUpgrades/Buttons/Request", "Request optional upgrades");

            var propertyItem = _mhpDevelopmentService.GetProperty(model.SiteCode, model.PlotCode);
            var developmentItem = _mhpDevelopmentService.GetDevelopment(propertyItem);

            var thankYouPageReplacements = new Dictionary<string, string>
            {
                {Constants.OptionsAndChoices.MhpDevelopmentLinkToken, developmentItem?.Url()},
                {Constants.OptionsAndChoices.MhpPropertyLinkToken, propertyItem?.Url()},
                {Constants.OptionsAndChoices.MeetTheTeamToken, _mhpRepository.GetContactTeamUrl(developmentItem)}
            };
            model.ThankYouDescription = _mhpRepository.GetFinalHtmlText(Context.Item?[Templates.Upgrades.Fields.ThankYouDescription], thankYouPageReplacements);
            model.ConfirmSelectionDescription = _mhpRepository.GetFinalHtmlText(Context.Item?[Templates.Upgrades.Fields.ConfirmSelectionDescription], thankYouPageReplacements);

            var selectUpgradesReplacements = new Dictionary<string, string>
            {
                    {Constants.OptionsAndChoices.MeetTheTeamToken, _mhpRepository.GetContactTeamUrl(developmentItem)}
            };

            if (upgradeParameters.IsAdminPlusPreviewMode)
            {
                model.IsPurchaser = true;
            }
            else
            {
                model.IsPurchaser = _mhpRepository.IsPropertyUserRoleAPurchaser(model.SiteCode, model.PlotCode);
            }

            if (model.IsPurchaser)
            {
                model.SelectUpgradesDescription = _mhpRepository.GetFinalHtmlText(
                        Context.Item[Templates.Upgrades.Fields.SelectUpgradesDescription],
                        selectUpgradesReplacements
                    );
            }
            else
            {
                model.SelectUpgradesDescription = _mhpRepository.GetFinalHtmlText(
                        Context.Item[Templates.Upgrades.Fields.SelectUpgradesDescriptionNonInteractive],
                        selectUpgradesReplacements
                    );
            }

            return model;
        }

        public Upgrades GetUpgrades(AdminPlusUpgradeParameters upgradeParameters)
        {
            var upgrades = new Upgrades();
            var userEmail = !upgradeParameters.IsAdminPlusPreviewMode ? _mhpRepository.GetUserEmail() : string.Empty;
            var adminPlusData = _adminUpgradesService?.GetUpgrades(userEmail, upgradeParameters);

            if (adminPlusData == null || adminPlusData.Success.Equals(false))
            {
                upgrades.Success = false;
                upgrades.Message = _dictionaryExtensions.Dictionary("/ErrorReceivingJson",
                    "Data could not be loaded. Please refresh your page or try again later.");

                return upgrades;
            }

            if (upgradeParameters.IsAdminPlusPreviewMode)
            {
                upgrades.IsPurchaser = true;
            }
            else
            {
                upgrades.IsPurchaser = _mhpRepository.IsPropertyUserRoleAPurchaser(upgradeParameters.SiteCode, upgradeParameters.PlotCode);
            }

            upgrades.Id = adminPlusData.Id;
            upgrades.UpgradesDataList = GetUpgradesDataList(adminPlusData.Upgrades, upgrades.IsPurchaser);
            upgrades.Status = adminPlusData.Status;

            return upgrades;
        }

        public AdminPlusStatus SetAdminPlusUpgrades(SetUpgrades upgrades, AdminPlusUpgradeParameters upgradesParameters)
        {
            AdminPlusStatus result;
            if (upgradesParameters.IsAdminPlusPreviewMode)
            {

                var adminPlusPreviewUpgrades = new AdminPlusSetPreviewUpgrades
                {
                    SiteCode = upgradesParameters.SiteCode,
                    PlotCode = upgradesParameters.PlotCode,
                    CategorySetId = upgrades.CategorySetId,
                    Requests = GetRequestData(upgrades)
                };

                result = _adminUpgradesService.SetUpgrades(adminPlusPreviewUpgrades);
            }
            else
            {
                var userEmail = _mhpRepository.GetUserEmail();
                var adminPlusUpgrades = new AdminPlusSetUpgrades
                {
                    UserEmail = userEmail,
                    SiteCode = upgradesParameters.SiteCode,
                    PlotCode = upgradesParameters.PlotCode,
                    CategorySetId = upgrades.CategorySetId,
                    //agreed hardcoded values
                    IsConfirmed = 1,
                    SubmittedByCustomer = 1,
                    Requests = GetRequestData(upgrades)
                };

                result = _adminUpgradesService.SetUpgrades(adminPlusUpgrades);
            }

            if (result.Success.Equals(false))
            {
                result.Message = _dictionaryExtensions.Dictionary("/ErrorReceivingJson",
                    "Data could not be loaded. Please refresh your page or try again later.");
            }

            return result;
        }

        private static string GetRequestData(SetUpgrades upgrades)
        {
            var requests = new List<AdminPlusSetUpgrade>();
            if (upgrades?.UpgradeOptions != null)
            {
                foreach (var upgrade in upgrades.UpgradeOptions)
                {
                    requests.Add(new AdminPlusSetUpgrade
                    {
                        CategoryId = upgrade.CategoryId,
                        OptionId = upgrade.OptionId
                    });
                }
            }
            return JsonConvert.SerializeObject(requests);
        }

        private List<Upgrade> GetUpgradesDataList(IEnumerable<AdminPlusUpgrade> adminPlusUpgrades, bool IsPurchaser)
        {
            var upgrades = new List<Upgrade>();
            foreach (var adminPlusUpgrade in adminPlusUpgrades)
            {
                var upgrade = new Upgrade
                {
                    Status = adminPlusUpgrade.Status,
                    Tooltip = GetStatusTooltip(adminPlusUpgrade.Status),
                    Id = adminPlusUpgrade.Id,
                    Image = adminPlusUpgrade.Image,
                    Selected = adminPlusUpgrade.Selected,
                    IsMultiple = adminPlusUpgrade.HasMultipleOptions,
                    Title = adminPlusUpgrade.Title,
                    Text = adminPlusUpgrade.Text,
                    UpgradeOptions = new List<UpgradeOption>()
                };

                foreach (var option in adminPlusUpgrade.UpgradeOptions.Select(adminPlusOption => new UpgradeOption
                {
                    Id = adminPlusOption.Id,
                    Image = adminPlusOption.Image,
                    PriceDetails = FormatPriceDetails(adminPlusOption, IsPurchaser),
                    Selected = adminPlusOption.Selected,
                    Text = adminPlusOption.Text,
                    Status = adminPlusOption.Status,
                    Title = adminPlusOption.Title
                }))
                {
                    upgrade.UpgradeOptions.Add(option);
                }

                upgrades.Add(upgrade);
            }

            return upgrades;
        }

        private string GetStatusTooltip(string adminPlusStatus)
        {
            var tooltip = string.Empty;
            switch (adminPlusStatus.ToLower())
            {
                case Constants.Upgrades.StatusPending:
                    tooltip = _dictionaryExtensions.Dictionary("/MhpUpgrades/StatusTooltips/Pending", "Pending Confirmation");
                    break;
                case Constants.Upgrades.StatusConfirmed:
                    tooltip = _dictionaryExtensions.Dictionary("/MhpUpgrades/StatusTooltips/Confirmed", "Confirmed");
                    break;
            }

            return tooltip;
        }

        private string FormatPriceDetails(AdminPlusUpgradeOption adminPlusOption, bool IsPurchaser)
        {
            if (IsPurchaser)
            {
                return adminPlusOption.ShowPOA == 1 ? _dictionaryExtensions.Dictionary("/MhpUpgrades/POA", "POA")
                                                    : SiteExtensions.FormatPrice(Convert.ToDecimal(adminPlusOption.Price));
            }
            else
            {
                return string.Empty;
            }
        }

    }
}