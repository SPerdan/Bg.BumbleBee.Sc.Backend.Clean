using BG.Feature.Navigation.Models;
using Sitecore.Data.Items;

namespace BG.Feature.Navigation.Services
{
    public interface IDevelopmentSubMenuService
    {
        DevelopmentSubMenuNavigationModel GetDevelopmentMenuModel(Item currentPage);
        string GetDevelopmentItemData(Item contextItem);
        string GetPhaseItemData(Item contextItem);
        string GetPropertyItemData(Item contextItem, string propertyId);
    }
}
