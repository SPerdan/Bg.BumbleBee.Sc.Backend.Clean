using BG.Feature.MyHomePlus.Models.ApiModels;
using BG.Feature.MyHomePlus.Repositories;
using BG.Feature.MyHomePlus.Repositories.ApiRepositories;
using BG.Foundation.AzureSearch.Models.PropertiesSearch;
using BG.Foundation.AzureSearch.Services.Mhp;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using Sitecore.Configuration;
using Sitecore.Links;
using Sitecore.Resources.Media;
using Sitecore.SecurityModel;
using System.Linq;
using BG.Foundation.QueryStringsManager.Utils;

namespace BG.Feature.MyHomePlus.Services.ApiServices
{
    public class MhpApiDevelopmentService : IMhpApiDevelopmentService
    {
        private readonly IMhpApiRepository _mhpApiRepository;
        private readonly IMhpPropertiesSearchService _mhpSearchService;
        private readonly IMhpRepository _mhpRepository;

        public MhpApiDevelopmentService(IMhpApiRepository mhpApiRepository,
            IMhpPropertiesSearchService mhpSearchService,
            IMhpRepository mhpRepository)
        {
            _mhpApiRepository = mhpApiRepository;
            _mhpSearchService = mhpSearchService;
            _mhpRepository = mhpRepository;
        }

        public DevelopmentApiModel GetDevelopmentModel(string siteCode)
        {
            var propertyId = GetPropertyBySiteCode(siteCode);
            if (string.IsNullOrEmpty(propertyId))
            {
                return null;
            }

            var development = _mhpApiRepository.GetDevelopmentByPropertyId(propertyId);
            if (development == null)
            {
                return null;
            }

            var urlOptions = LinkManager.GetDefaultUrlOptions();
            urlOptions.AlwaysIncludeServerUrl = false;// we exclude the server URL because the domain is taken from GroupWebsite Sitecore Item
            var developmentUrl = LinkManager.GetItemUrl(development, urlOptions);

            var mediaUrlOption = new MediaUrlOptions
            {
                AlwaysIncludeServerUrl = false,

            };

            var devTheme = _mhpRepository.GetDevelopmentTheme(development);

            var buyingGuidePreviewUrl =
                GetPreviewPageUrl(Settings.GetSetting(Constants.SettingsItems.BuyingGuidePreviewItemPath), urlOptions);
            var livingGuidePreviewUrl =
                GetPreviewPageUrl(Settings.GetSetting(Constants.SettingsItems.LivingGuidePreviewItemPath), urlOptions);
            var optionsAndChoicesPreviewUrl =
                GetPreviewPageUrl(Settings.GetSetting(Constants.OptionsAndChoices.OptionsAndChoicesPreviewPageItemPath),
                    urlOptions);
            var upgradesPreviewUrl =
                GetPreviewPageUrl(Settings.GetSetting(Constants.SettingsItems.UpgradesPreviewItemPath), urlOptions);

            using (new SecurityDisabler())
            {
                var mhpDevelopments = ItemExtensions.GetMyHomeItem().GetChildren()
                    .FirstOrDefault(item => item.TemplateID == Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusDevelopmentsPage);

                var optionsAndChoicesItem = mhpDevelopments?.GetChildren()
                .FirstOrDefault(item => item.TemplateID == Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusOptionsAndChoicesPage);
                var optionsAndChoicesUrl = optionsAndChoicesItem != null ? LinkManager.GetItemUrl(optionsAndChoicesItem, urlOptions) : string.Empty;

                var upgradesItem = mhpDevelopments?.GetChildren()
                    .FirstOrDefault(item => item.TemplateID == Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusUpgradesPage);
                var upgradesUrl = upgradesItem != null ? LinkManager.GetItemUrl(upgradesItem, urlOptions) : string.Empty;
                
                var developmentModel = new DevelopmentApiModel
                {
                    Name = development[Templates.Pages.MyHomePlusDevelopmentPage.Fields.PageTitle],
                    Url = _mhpApiRepository.ComposeExternalUrl(developmentUrl),
                    BrandDivision = _mhpApiRepository.GetBrandNameFromField(development.Fields[Templates.Pages.MyHomePlusDevelopmentPage.Fields.Brand]),
                    ConstructionProgressPageUrl = _mhpApiRepository.ComposeExternalUrl(development.LinkFieldUrl(Templates.Pages.MyHomePlusDevelopmentPage.Fields.ConstructionProgress, urlOptions)),
                    UpgradesPageUrl = _mhpApiRepository.ComposeExternalUrl(upgradesUrl),
                    OptionsAndChoicesPageUrl = _mhpApiRepository.ComposeExternalUrl(optionsAndChoicesUrl),
                    Logo = _mhpApiRepository.ComposeExternalUrl(MediaItemHelper.GetImageFieldUrl(development.Fields[Foundation.BaseTemplates.Templates.DevelopmentLogo.Fields.DevelopmentLogo], true, mediaUrlOption)),
                    Image = _mhpApiRepository.ComposeExternalUrl(MediaItemHelper.GetImageFieldUrl(development.Fields[Templates.Pages.MyHomePlusDevelopmentPage.Fields.PreviewImage], true, mediaUrlOption)),
                    PrimaryColor = devTheme.PrimaryColor,
                    SecondaryColor = devTheme.SecondaryColor,
                    TertiaryColor = devTheme.TertiaryColor,
                    PropertyTableLinkColor = devTheme.PropertyTableLinkColor,
                    BuyingGuidePreviewPageUrl = QueryStringsHelper.AppendQueryStrings(_mhpApiRepository.ComposeExternalAuthoringUrl(buyingGuidePreviewUrl), WebsiteQueryStrings.PreviewDevice, Constants.PageMode.PreviewPageMode) ,
                    LivingGuidePreviewPageUrl = QueryStringsHelper.AppendQueryStrings(_mhpApiRepository.ComposeExternalAuthoringUrl(livingGuidePreviewUrl), WebsiteQueryStrings.PreviewDevice, Constants.PageMode.PreviewPageMode),
                    OptionsAndChoicesPreviewPageUrl = QueryStringsHelper.AppendQueryStrings(_mhpApiRepository.ComposeExternalAuthoringUrl(optionsAndChoicesPreviewUrl), WebsiteQueryStrings.PreviewDevice, Constants.PageMode.PreviewPageMode),
                    UpgradesPreviewPageUrl = QueryStringsHelper.AppendQueryStrings(_mhpApiRepository.ComposeExternalAuthoringUrl(upgradesPreviewUrl), WebsiteQueryStrings.PreviewDevice, Constants.PageMode.PreviewPageMode)
                };
                return developmentModel;
            }
        }

        private string GetPropertyBySiteCode(string siteCode)
        {
            var query = new PropertiesQuery
            {
                SiteCode = siteCode
            };
            var searchResults = _mhpSearchService.GetProperty(query);
            var propertyItemId = searchResults?.ItemId.ToString();

            return propertyItemId;
        }

        private string GetPreviewPageUrl(string itemPath, UrlOptions urlOptions)
        {
            var previewItem = _mhpRepository.GetItem(itemPath);
            return previewItem != null ? LinkManager.GetItemUrl(previewItem, urlOptions) : string.Empty;
        }
    }
}