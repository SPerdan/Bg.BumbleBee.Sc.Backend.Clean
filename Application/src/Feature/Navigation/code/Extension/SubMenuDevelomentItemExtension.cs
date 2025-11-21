using Sitecore.Data.Items;
using static BG.Foundation.BumbleBeeScSettings.Constants;

namespace BG.Feature.Navigation.Extension
{
    public static class SubMenuDevelomentItemExtension
    {
        public static string GetLinkForDevelopmentMenuItems(this Item item)
        {
            if (item.HasChildren)
            {
                return string.Empty;
            }
            return "#" + AnchorLinks.AnchorPrefix + item.ID.ToShortID();
        }
    }
}