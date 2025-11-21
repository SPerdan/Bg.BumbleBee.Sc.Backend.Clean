using BG.Feature.Navigation.Models;
using BG.Feature.Navigation.Repositories;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using Sitecore.Data.Items;


namespace BG.Feature.Navigation.Services
{
    public class PhaseSubmenuService : IPhaseSubmenuService
    {
        readonly INavigationRepository _navigationRepository;
        public PhaseSubmenuService(INavigationRepository navigationRepository)
        {
            _navigationRepository = navigationRepository;

        }
        public PhaseSubMenuNavigationModel GetPhaseMenuModel(Item currentPage)
        {
            PhaseSubMenuNavigationModel model = new PhaseSubMenuNavigationModel();
            Item development = currentPage.Parent;
            if (currentPage.HasLayout())
            {
                model.DevelopmentMenuItemList = _navigationRepository.GetMenuItemsSettingsFromPageRenderings(development);
                model.MenuItemList = _navigationRepository.GetMenuItemsSettingsFromPageRenderings(currentPage);
                model.SubmenuDataSource = _navigationRepository.GetSubmenuDataSourceItem(Constants.SubmenuDevelopmentPaths.PhasesMenuSettingsPath);
                model.PhoneNumber = _navigationRepository.GetDevelopmentPhoneNumber(development);
                model.MobileMenuItemList = _navigationRepository.GetMobileMenuItems(model.SubmenuDataSource);

                var hasPhaseLogo = !(currentPage.TemplateID.Equals(Templates.PhasePage.ID) && string.IsNullOrEmpty(currentPage.Fields[Templates.DevelopmentLogo.Fields.MobileDevelopmentLogo].Value));
                model.LogoItem = hasPhaseLogo ? currentPage : development;
            }
            return model;
        }
    }
}