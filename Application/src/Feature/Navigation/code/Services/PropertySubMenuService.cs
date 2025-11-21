using BG.Feature.Developments.Repositories;
using BG.Feature.Developments.Services;
using BG.Feature.Navigation.Models;
using BG.Feature.Navigation.Repositories;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using Sitecore.Data;
using Sitecore.Data.Items;

namespace BG.Feature.Navigation.Services
{
    public class PropertySubMenuService : IPropertySubMenuService
    {
        readonly INavigationRepository _navigationRepository;

        private readonly IDevelopmentsRepository _developmentsRepository;

        private readonly IPropertiesService _propertiesService;

        public PropertySubMenuService(INavigationRepository navigationRepository, IDevelopmentsRepository developmentsRepository, IPropertiesService propertiesService)
        {
            _navigationRepository = navigationRepository;
            _developmentsRepository = developmentsRepository;
            _propertiesService = propertiesService;
        }

        public PropertySubMenuNavigationModel GetPropertyMenuModel(string developmentId, ID propertyId)
        {
            PropertySubMenuNavigationModel model = new PropertySubMenuNavigationModel();
            Database db = Sitecore.Context.Database;
            Item development = db.GetItem(new ID(developmentId));
            if (development != null && development.HasLayout())
            {
                model.DevelopmentMenuItemList = _navigationRepository.GetMenuItemsSettingsFromPageRenderings(development);
                model.SubmenuDataSource = _navigationRepository.GetSubmenuDataSourceItem(Constants.SubmenuDevelopmentPaths.PropertiesMenuSettngsPath);
                model.PhoneNumber = _navigationRepository.GetDevelopmentPhoneNumber(development);
                model.Development = development;
                model.MobileMenuItemList = _navigationRepository.GetMobileMenuItems(model.SubmenuDataSource);
                model.LogoItem = development;
                model.LogoLink = development.Url();
            }

            var propertyPage = _developmentsRepository.GetItem(propertyId);

            if (propertyPage != null && propertyPage.TemplateID == Templates.DynamicsData.Property.ID)
            {
                var dynamicsPhaseId = _developmentsRepository.GetFieldValue(propertyPage, Templates.DynamicsData.Property.Fields.PhaseID);

                var phasePage = _propertiesService.GetRelatedPhasePage(dynamicsPhaseId);

                if (phasePage != null && !string.IsNullOrEmpty(phasePage.Fields[Templates.DevelopmentLogo.Fields.MobileDevelopmentLogo].Value))
                {
                    model.LogoItem = phasePage;
                    model.LogoLink = phasePage.Url();
                }
            }

            return model;
        }
    }
}