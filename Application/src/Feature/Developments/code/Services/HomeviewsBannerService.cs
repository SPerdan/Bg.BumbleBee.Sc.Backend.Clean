using BG.Feature.Developments.Models;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.Dictionary.Helpers;
using Sitecore.Configuration;

namespace BG.Feature.Developments.Services
{
    public class HomeviewsBannerService : IHomeviewsBannerService
    {
        private readonly IDictionaryExtensions _dictionaryExtensions;

        public HomeviewsBannerService(IDictionaryExtensions dictionaryExtensions)
        {
            _dictionaryExtensions = dictionaryExtensions;
        }

        public HomeviewsBanner GetHomeviewsBanner()
        {
            var homeviewsBannerModel = new HomeviewsBanner();
            var item = ItemExtensions.GetItemByPath(Settings.GetSetting(Constants.HomeviewsBanner.Path));
            if (item != null)
            {
                homeviewsBannerModel.LeftImage = MediaItemHelper.GetImageData(item, Templates.HomeviewsBanner.StarsLogo);
                homeviewsBannerModel.RightImage = MediaItemHelper.GetImageData(item, Templates.HomeviewsBanner.BrandLogo);
                homeviewsBannerModel.RedirectUrl = item[Templates.HomeviewsBanner.RedirectUrl];
            }
            var bannerText = _dictionaryExtensions.Dictionary(Settings.GetSetting(Constants.HomeviewsBanner.Text));
            homeviewsBannerModel.BannerText = string.IsNullOrWhiteSpace(bannerText) ? string.Empty : bannerText;
            return homeviewsBannerModel;
        }
    }
}