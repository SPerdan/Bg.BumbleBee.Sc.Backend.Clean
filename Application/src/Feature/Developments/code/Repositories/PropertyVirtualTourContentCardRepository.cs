using BG.Foundation.BumbleBeeScSettings.Extensions;
using Sitecore.Data.Items;
using System.Linq;

namespace BG.Feature.Developments.Repositories
{
    public class PropertyVirtualTourContentCardRepository : IPropertyVirtualTourContentCardRepository
    {
        public Item GetPropertyVirtualTourContentCards(Item propertyPage)
        {
            var plotCode = propertyPage[Templates.Pages.PropertyPage.Fields.PlotCode];
            var siteCode = propertyPage[Templates.Pages.PropertyPage.Fields.SiteCode];
            var rootPath = Sitecore.Configuration.Settings.GetSetting(Constants.SettingsItems.PropertyVirtualTourContentCardPath);
            Item value = null;
            if (!string.IsNullOrWhiteSpace(rootPath))
            {
                string folder;

                if (!string.IsNullOrWhiteSpace(siteCode) && !string.IsNullOrWhiteSpace(plotCode))
                {
                    folder = $"{rootPath}/{siteCode}/{plotCode}";
                    var item = ItemExtensions.GetItemByPath(folder, false);
                    if (item != null && item.HasChildren && item.Children.Any(a => a.TemplateID == Templates.PropertyVirtualTourContentCard.ID))
                    {
                        value = item.Children.First(f => f.TemplateID == Templates.PropertyVirtualTourContentCard.ID);
                    }
                }
            }
            return value;
        }
    }
}