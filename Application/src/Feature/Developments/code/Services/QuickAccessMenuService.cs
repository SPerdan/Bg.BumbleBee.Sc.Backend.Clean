using BG.Feature.Developments.Models;
using BG.Feature.Developments.Repositories;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using Sitecore.Data;
using Sitecore.Data.Items;

namespace BG.Feature.Developments.Services
{
    public class QuickAccessMenuService : IQuickAccessMenuService
    {
        private readonly IDevelopmentsRepository _developmentsRepository;

        public QuickAccessMenuService(IDevelopmentsRepository developmentsRepository)
        {
            _developmentsRepository = developmentsRepository;
        }

        public QuickAccessMenu GetDevelopmentsCurrentData(string propertyId)
        {
            var contextItem = Sitecore.Context.Item;
            var model = new QuickAccessMenu();

            if (contextItem == null)
            {
                return model;
            }

            var currentRenderingItem = _developmentsRepository.GetRenderingDataSourceItem();

            if (currentRenderingItem == null)
            {
                return model;
            }

            model.CurrentRenderingItem = currentRenderingItem;


            GetDevelopmentItemData(contextItem, model);

            GetPhaseItemData(contextItem, model);

            GetPropertyItemData(contextItem, model, propertyId);

            model.SavedFavoritesUrl = ItemExtensions.GetPageUrlFromReferencedItem(
                Foundation.BaseTemplates.Templates.GroupWebsiteHomePage.Fields.RedirectAfterSave, Constants.QuickMenuSaveSettings.SettingPath);
            model.SignInUrl = ItemExtensions.GetPageUrlFromReferencedItem(
                Foundation.BaseTemplates.Templates.GroupWebsiteHomePage.Fields.RedirectToSignIn, Constants.QuickMenuSaveSettings.SettingPath);

            return model;
        }
        
        private static void GetDevelopmentItemData(Item contextItem, QuickAccessMenu model)
        {
            if (!contextItem.TemplateID.Equals(Templates.Pages.DevelopmentPage.ID))
            {
                return;
            }

            var relatedDevelopment = contextItem.Fields[Templates.Pages.DevelopmentPage.Fields.RelatedDevelopment].Value;

            if (string.IsNullOrEmpty(relatedDevelopment))
            {
                return;
            }

            var developmentItem = ItemExtensions.GetItemById(new ID(relatedDevelopment));
            if (developmentItem != null)
            {
                model.DevelopmentId = developmentItem.Fields[Templates.DynamicsData.Development.Fields.DevelopmentID].Value;
            }
        }

        private static void GetPhaseItemData(Item contextItem, QuickAccessMenu model)
        {
            if (!contextItem.TemplateID.Equals(Templates.Pages.PhasePage.ID))
            {
                return;
            }

            var relatedPhase = contextItem.Fields[Templates.Pages.PhasePage.Fields.RelatedPhase].Value;

            if (string.IsNullOrEmpty(relatedPhase))
            {
                return;
            }

            var phaseItem = ItemExtensions.GetItemById(new ID(relatedPhase));

            if (phaseItem != null)
            {
                model.PhaseId = phaseItem.Fields[Templates.DynamicsData.Phase.Fields.PhaseID].Value;
            }

        }

        private static void GetPropertyItemData(Item contextItem, QuickAccessMenu model, string propertyId)
        {
            if (string.IsNullOrEmpty(propertyId) ||
                !contextItem.TemplateID.Equals(Templates.Pages.PropertyPage.ID))
            {
                return;
            }

            var longPropertyId = new ID(propertyId);

            if (longPropertyId == ID.Null)
            {
                return;
            }

            var relatedPropertyItem = ItemExtensions.GetItemById(longPropertyId);
            if (relatedPropertyItem != null)
            {
                model.PropertyId = relatedPropertyItem.Fields[Templates.DynamicsData.Property.Fields.PropertyID].Value;
            }

        }
    }
}