using BG.Feature.Navigation.Models;
using BG.Feature.Navigation.Repositories;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using Sitecore.Data.Items;

namespace BG.Feature.Navigation.Services
{
    public class CommercialUnitsSubmenuService : ICommercialUnitsSubmenuService
    {
        private readonly INavigationRepository _navigationRepository;
        public CommercialUnitsSubmenuService(INavigationRepository navigationRepository)
        {
            _navigationRepository = navigationRepository;
        }

        public CommercialUnitsSubmenuModel GetSubmenu(Item currentPage)
        {
            CommercialUnitsSubmenuModel submenuModel = new CommercialUnitsSubmenuModel();

            if (currentPage.HasLayout())
            {
                submenuModel.MenuItemList = _navigationRepository.GetMenuItemsSettingsFromPageRenderings(currentPage);
                submenuModel.SubmenuDataSource = _navigationRepository.GetSubmenuDataSourceItem(Constants.SubmenuDevelopmentPaths.CommercialUnitsMenuSettingsPath);
            }

            return submenuModel;
        }
    }
}