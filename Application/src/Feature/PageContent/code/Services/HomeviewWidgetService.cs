using BG.Feature.PageContent.Models;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using Sitecore.Configuration;

namespace BG.Feature.PageContent.Services
{
    public class HomeviewWidgetService : IHomeviewWidgetService
    {
        public HomeviewWidget GetIHomeviewWidgetScript()
        {
            var item = ItemExtensions.GetItemByPath(Settings.GetSetting(Constants.HomeviewWidgetPath));
            return new HomeviewWidget() { Script = item[Templates.HomeviewWidget.Fields.Script] };
        }
    }
}