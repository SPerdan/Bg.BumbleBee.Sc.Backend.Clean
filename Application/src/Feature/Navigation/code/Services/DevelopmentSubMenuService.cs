using BG.Feature.Navigation.Models;
using BG.Feature.Navigation.Repositories;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using Sitecore.Data;
using Sitecore.Data.Items;

namespace BG.Feature.Navigation.Services
{
    public class DevelopmentSubMenuService : IDevelopmentSubMenuService
    {
        readonly INavigationRepository _navigationRepository;

        public DevelopmentSubMenuService(INavigationRepository navigationRepository)
        {
            _navigationRepository = navigationRepository;

        }
        public DevelopmentSubMenuNavigationModel GetDevelopmentMenuModel(Item currentPage)
        {
            DevelopmentSubMenuNavigationModel model = new DevelopmentSubMenuNavigationModel();
            if (currentPage.HasLayout())
            {
                model.MenuItemList = _navigationRepository.GetMenuItemsSettingsFromPageRenderings(currentPage);
                model.SubmenuDataSource = _navigationRepository.GetSubmenuDataSourceItem(Constants.SubmenuDevelopmentPaths.DevelopmentsMenuSettingsPath);
                model.PhoneNumber = _navigationRepository.GetDevelopmentPhoneNumber(currentPage);
                model.MobileMenuItemList = _navigationRepository.GetMobileMenuItems(model.SubmenuDataSource);
            }
            return model;
        }

        public string GetDevelopmentItemData(Item contextItem)
        {
            if (!contextItem.TemplateID.Equals(Templates.Pages.DevelopmentPage.ID))
            {
                return string.Empty;
            }

            var relatedDevelopment = contextItem.Fields[Templates.Pages.DevelopmentPage.Fields.RelatedDevelopment].Value;

            if (string.IsNullOrEmpty(relatedDevelopment))
            {
                return string.Empty;
            }

            var developmentItem = ItemExtensions.GetItemById(new ID(relatedDevelopment));
            if (developmentItem != null)
            {
                return developmentItem.Fields[Templates.DynamicsData.Development.Fields.DevelopmentID].Value;
            }

            return string.Empty;
        }

        public string GetPhaseItemData(Item contextItem)
        {
            if (!contextItem.TemplateID.Equals(Templates.Pages.PhasePage.ID))
            {
                return string.Empty;
            }

            var relatedPhase = contextItem.Fields[Templates.Pages.PhasePage.Fields.RelatedPhase].Value;

            if (string.IsNullOrEmpty(relatedPhase))
            {
                return string.Empty;
            }

            var phaseItem = ItemExtensions.GetItemById(new ID(relatedPhase));

            if (phaseItem != null)
            {
                return phaseItem.Fields[Templates.DynamicsData.Phase.Fields.PhaseID].Value;
            }
            return string.Empty;
        }

        public string GetPropertyItemData(Item contextItem, string propertyId)
        {
            if (string.IsNullOrEmpty(propertyId) ||
                !contextItem.TemplateID.Equals(Templates.Pages.PropertyPage.ID))
            {
                return string.Empty;
            }

            var longPropertyId = new ID(propertyId);

            if (longPropertyId == ID.Null)
            {
                return string.Empty;
            }

            var relatedPropertyItem = ItemExtensions.GetItemById(longPropertyId);
            if (relatedPropertyItem != null)
            {
                return relatedPropertyItem.Fields[Templates.DynamicsData.Property.Fields.PropertyID].Value;
            }
            return string.Empty;
        }
    }
}