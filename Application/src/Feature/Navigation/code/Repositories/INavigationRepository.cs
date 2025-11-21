using Sitecore.Data;
using Sitecore.Data.Items;
using System.Collections.Generic;

namespace BG.Feature.Navigation.Repositories
{
    public interface INavigationRepository
    {
        IEnumerable<Item> GetItemsFromNavigationSettings();
        IEnumerable<Item> GetBreadcrumbItems(Item rootItem, Item currentItem, bool isSpecialItem = false);
        IEnumerable<ID> GetMenuItemsSettingsFromPageRenderings(Item developmentPage);
        IEnumerable<Item> GetMobileMenuItems(Item rootItem);
        string GetDevelopmentPhoneNumber(Item development);
        Item GetSubmenuDataSourceItem(string submenuSettingPath);
        Item GetMyHomePlusRootItem(Item currentItem);
    }
}
