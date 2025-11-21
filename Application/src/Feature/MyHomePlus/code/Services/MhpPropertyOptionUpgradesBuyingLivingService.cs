using BG.Feature.MyHomePlus.Models.Properties;
using BG.Feature.MyHomePlus.Repositories;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.Dictionary.Helpers;
using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels;
using BG.Foundation.QueryStringsManager.Utils;
using Sitecore.Links;
using Sitecore.Resources.Media;
using System.Collections.Generic;
using System.Linq;
using DateTime = System.DateTime;

namespace BG.Feature.MyHomePlus.Services
{
    public class MhpPropertyOptionUpgradesBuyingLivingService : IMhpPropertyOptionUpgradesBuyingLivingService
    {
        private readonly IMhpRepository _repository;
        private readonly IDictionaryExtensions _dictionaryExtensions;

        public MhpPropertyOptionUpgradesBuyingLivingService(IMhpRepository repository, IDictionaryExtensions dictionaryExtensions)
        {
            _repository = repository;
            _dictionaryExtensions = dictionaryExtensions;
        }

        public PropertyOptionUpgradesBuyingLivingModel GetModel()
        {
            var userEmail = _repository.GetUserEmail() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(userEmail) && Sitecore.Context.PageMode.IsNormal)
            {
                return null;
            }
            var propertyPage = Sitecore.Context.Item;
            var siteCode = _repository.GetPropertySiteCode(propertyPage);
            var plotCode = _repository.GetPropertyPlotCode(propertyPage);
            var marketingNumber = _repository.GetPropertyMarketingNumber(propertyPage);
            if (string.IsNullOrWhiteSpace(siteCode) || string.IsNullOrWhiteSpace(plotCode))
            {
                return null;
            }

            var adminPlusData = _repository.GetOptionAndChoicesForProperty(userEmail, siteCode, plotCode, marketingNumber);
            if (adminPlusData == null || adminPlusData.Success.Equals(false)
                                      || (adminPlusData.BuyingGuide.Equals(false) &&
                                          adminPlusData.OptionsAndChoices.Equals(false) &&
                                          adminPlusData.Upgrades.Equals(false) &&
                                          adminPlusData.LivingGuide.Equals(false)))
            {
                return null;
            }
            adminPlusData.MarketingNumber = marketingNumber;
            var dataSource = ItemExtensions.GetRenderingDataSourceItem();
            if (dataSource == null)
            {
                return null;
            }

            var model = new PropertyOptionUpgradesBuyingLivingModel
            {
                ShowComponent = true
            };
            var listOfBoxes = new List<OptionAndChoicesListElement>();
            var mediaUrlOption = new MediaUrlOptions
            {
                AlwaysIncludeServerUrl = false,
            };
            var queryString = ("?" + WebsiteQueryStrings.SiteCode.Description()
                                        + "=" + siteCode
                                        + "&" + WebsiteQueryStrings.PlotCode.Description()
                                        + "=" + plotCode
                                    ).ToLower();

            if (adminPlusData.OptionsAndChoices.Equals(true))
            {
                var listElement = GetOptionAndChoicesBoxContent(adminPlusData);
                listElement.Image = MediaItemHelper.GetImageFieldUrl(dataSource.Fields[Templates.PropertyOptionUpgradesBuyingLiving.Fields.OptionAndChoicesCardImage], true, mediaUrlOption);
                listElement.Image = HashingUtils.ProtectAssetUrl(ReplaceSpaceWithHyphen(listElement.Image));
                listElement.Url =
                    dataSource.LinkFieldUrl(
                        Templates.PropertyOptionUpgradesBuyingLiving.Fields
                            .OptionAndChoicesPageLink, UrlOptions.DefaultOptions) + queryString;

                listOfBoxes = listOfBoxes.Append(listElement).ToList();
            }

            if (adminPlusData.Upgrades.Equals(true))
            {
                var listElement = GetUpgradesBoxContent(adminPlusData);
                listElement.Image = MediaItemHelper.GetImageFieldUrl(dataSource.Fields[Templates.PropertyOptionUpgradesBuyingLiving.Fields.UpgradesCardImage], true, mediaUrlOption);
                listElement.Image = HashingUtils.ProtectAssetUrl(ReplaceSpaceWithHyphen(listElement.Image));
                listElement.Url =
                    dataSource.LinkFieldUrl(
                        Templates.PropertyOptionUpgradesBuyingLiving.Fields
                            .UpgradesPageLink, UrlOptions.DefaultOptions).ToLower() + queryString;

                listOfBoxes = listOfBoxes.Append(listElement).ToList();
            }

            if (adminPlusData.BuyingGuide.Equals(true))
            {
                var listElement = GetBuyingGuideBoxContent(adminPlusData);
                listElement.Image = MediaItemHelper.GetImageFieldUrl(dataSource.Fields[Templates.PropertyOptionUpgradesBuyingLiving.Fields.BuyingGuideCardImage], true, mediaUrlOption);
                listElement.Image = HashingUtils.ProtectAssetUrl(ReplaceSpaceWithHyphen(listElement.Image));
                listElement.Url =
                    dataSource.LinkFieldUrl(
                        Templates.PropertyOptionUpgradesBuyingLiving.Fields
                            .BuyingGuidePageLink, UrlOptions.DefaultOptions).ToLower() + queryString;

                listOfBoxes = listOfBoxes.Append(listElement).ToList();
            }

            if (adminPlusData.LivingGuide.Equals(true))
            {
                var listElement = GetLivingGuideBoxContent(adminPlusData);
                listElement.Image = MediaItemHelper.GetImageFieldUrl(dataSource.Fields[Templates.PropertyOptionUpgradesBuyingLiving.Fields.LivingGuideCardImage], true, mediaUrlOption);
                listElement.Image = HashingUtils.ProtectAssetUrl(ReplaceSpaceWithHyphen(listElement.Image));
                listElement.Url =
                    dataSource.LinkFieldUrl(
                        Templates.PropertyOptionUpgradesBuyingLiving.Fields
                            .LivingGuidePageLink, UrlOptions.DefaultOptions).ToLower() + queryString;

                listOfBoxes = listOfBoxes.Append(listElement).ToList();
            }

            model.Boxes = listOfBoxes;

            return model;
        }

        private OptionAndChoicesListElement GetOptionAndChoicesBoxContent(AdminPlusProperty apiData)
        {
            var showAvailableOption =
                ShowAvailableOption(apiData.OptionsAndChoicesDeadline, apiData.OptionsAndChoicesStatus);
            var text = showAvailableOption
                ? _dictionaryExtensions.Dictionary("/MyHomePlusProperty/MyHomePlusOptionUpgradesBuyingGuideLivingGuide/OptionAndChoicesAvailableText",
                    "Option and Choices are available for selection for property {0} *")
                : _dictionaryExtensions.Dictionary("/MyHomePlusProperty/MyHomePlusOptionUpgradesBuyingGuideLivingGuide/OptionAndChoicesFinishedText", "Options & Choices have been selected for property {0}*");

            var buttonText = showAvailableOption
                ? _dictionaryExtensions.Dictionary("/MyHomePlusProperty/MyHomePlusOptionUpgradesBuyingGuideLivingGuide/OptionAndChoicesAvailableButtonText",
                    "Select Option & Choices")
                : _dictionaryExtensions.Dictionary("/MyHomePlusProperty/MyHomePlusOptionUpgradesBuyingGuideLivingGuide/OptionAndChoicesFinishedButtonText", "View Options & Choices"); ;

            var listElement = new OptionAndChoicesListElement
            {
                Title = _dictionaryExtensions.Dictionary("/MyHomePlusProperty/MyHomePlusOptionUpgradesBuyingGuideLivingGuide/OptionAndChoicesTitle", "Option & Choices"),
                Text = string.Format(text, apiData.MarketingNumber),
                ButtonText = buttonText,
            };

            return listElement;
        }

        private OptionAndChoicesListElement GetUpgradesBoxContent(AdminPlusProperty apiData)
        {
            var showAvailableOption = ShowAvailableOption(apiData.UpgradeDeadline, apiData.UpgradeStatus);
            var text = showAvailableOption
                ? _dictionaryExtensions.Dictionary("/MyHomePlusProperty/MyHomePlusOptionUpgradesBuyingGuideLivingGuide/UpgradesAvailableText",
                    "Upgrades are available for this property {0}")
                : _dictionaryExtensions.Dictionary("/MyHomePlusProperty/MyHomePlusOptionUpgradesBuyingGuideLivingGuide/UpgradesFinishedText", "View selected Upgrades for this property {0}");

            var buttonText = showAvailableOption
                ? _dictionaryExtensions.Dictionary("/MyHomePlusProperty/MyHomePlusOptionUpgradesBuyingGuideLivingGuide/UpgradesAvailableButtonText",
                    "Select Upgrades")
                : _dictionaryExtensions.Dictionary("/MyHomePlusProperty/MyHomePlusOptionUpgradesBuyingGuideLivingGuide/UpgradesFinishedButtonText", "View Upgrades"); ;

            var listElement = new OptionAndChoicesListElement
            {
                Title = _dictionaryExtensions.Dictionary("/MyHomePlusProperty/MyHomePlusOptionUpgradesBuyingGuideLivingGuide/UpgradesTitle", "Upgrades"),
                Text = string.Format(text, apiData.MarketingNumber),
                ButtonText = buttonText,
            };

            return listElement;
        }

        private OptionAndChoicesListElement GetBuyingGuideBoxContent(AdminPlusProperty apiData)
        {
            var text = _dictionaryExtensions.Dictionary("/MyHomePlusProperty/MyHomePlusOptionUpgradesBuyingGuideLivingGuide/BuyingGuideText", "Your Buying Guide for property {0} is now available to view.");
            var listElement = new OptionAndChoicesListElement
            {
                Title = _dictionaryExtensions.Dictionary("/MyHomePlusProperty/MyHomePlusOptionUpgradesBuyingGuideLivingGuide/BuyingGuideTitle", "Buying Guide"),
                Text = string.Format(text, apiData.MarketingNumber),
                ButtonText = _dictionaryExtensions.Dictionary("/MyHomePlusProperty/MyHomePlusOptionUpgradesBuyingGuideLivingGuide/BuyingGuideButtonText", "Access My Buying Guide"),
            };

            return listElement;
        }

        private OptionAndChoicesListElement GetLivingGuideBoxContent(AdminPlusProperty apiData)
        {
            var text = _dictionaryExtensions.Dictionary("/MyHomePlusProperty/MyHomePlusOptionUpgradesBuyingGuideLivingGuide/LivingGuideText", "Your Living Guide for property {0} is now available to view.e");
            var listElement = new OptionAndChoicesListElement
            {
                Title = _dictionaryExtensions.Dictionary("/MyHomePlusProperty/MyHomePlusOptionUpgradesBuyingGuideLivingGuide/LivingGuideTitle", "Living Guide"),
                Text = string.Format(text, apiData.MarketingNumber),
                ButtonText = _dictionaryExtensions.Dictionary("/MyHomePlusProperty/MyHomePlusOptionUpgradesBuyingGuideLivingGuide/LivingGuideButtonText", "Access My Living Guide"),
            };

            return listElement;
        }

        private bool ShowAvailableOption(DateTime? date, int status)
        {

            if (status == Foundation.ExternalWebAPI.Constants.PropertyStatuses.Set)
            {
                return false;
            }

            if (status == Foundation.ExternalWebAPI.Constants.PropertyStatuses.NotSet && (date != null && date < DateTime.Now))
            {
                return false;
            }

            return true;
        }

        private static string ReplaceSpaceWithHyphen(string str)
        {
            if (str != null)
            {
                return str.Replace(" ", "-");
            }
            else
            {
                return string.Empty;
            }
        }
    }
}