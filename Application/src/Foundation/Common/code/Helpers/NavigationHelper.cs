using System.Linq;
using Sitecore.Data;
using Sitecore.Data.Fields;
using Sitecore.Data.Items;
using System.Web.Mvc;
using BG.Foundation.Common.Repositories;
using BG.Foundation.QueryStringsManager.Utils;
using Sitecore;
using BG.Foundation.AzureSearch.Services.DynamicsSearch.Phase;

namespace BG.Foundation.Common.Helpers
{
    public static class NavigationHelper
    {
        public static bool HideCTA(ID id)
        {
            var page = Context.Item;
            if (page.TemplateID.Equals(Templates.DevelopmentPage.ID) || page.TemplateID.Equals(Templates.PhasePage.ID))
            {
                return IsChecked(page, id);
            }
            else if (page.TemplateID.Equals(Templates.PropertyPage.ID))
            {
                var propertyHasDynamicSetup = PropertyHasDynamicSetup();
                if (propertyHasDynamicSetup.HasValue && propertyHasDynamicSetup.Value)
                {
                    return true;
                }
                var phasePage = GetPhasePage();
                if (phasePage != null)
                {
                    return IsChecked(phasePage, id);
                }
                var developmentPage = GetDevelopmentPage();
                if (developmentPage != null)
                {
                    return IsChecked(developmentPage, id);
                }
            }
            return false;
        }

        private static bool IsChecked(Item item, ID id)
        {
            CheckboxField checkboxField = item.Fields[id];
            if (checkboxField != null)
            {
                return checkboxField.Checked;
            }
            return false;
        }

        private static Item GetPhasePage()
        {
            var propertyId = QueryStringsHelper.RequestQueryString(BumbleBeeScSettings.Constants.QueryStrings.PropertyId);
            var repo = GetPropertiesRepository();
            if (repo == null)
            {
                return null;
            }

            if (ShortID.TryParse(propertyId, out var propertyPageId))
            {
                var propertyPage = Context.Database.GetItem(propertyPageId.ToID());
                if (propertyPage == null)
                {
                    return null;
                }
                var dynamicsPhaseId = propertyPage.Fields[Templates.PropertyPage.Fields.PhaseId]?.Value;
                if (string.IsNullOrWhiteSpace(dynamicsPhaseId))
                {
                    return null;
                }
                var dynamicsPhasesSearchService = GetDynamicsPhasesSearchService();
                if (dynamicsPhasesSearchService == null)
                {
                    return null;
                }
                return dynamicsPhasesSearchService.GetRelatedPhasePage(dynamicsPhaseId);
            }
            return null;
        }

        private static Item GetDevelopmentPage()
        {
            var developmentId = QueryStringsHelper.RequestQueryString(BumbleBeeScSettings.Constants.QueryStrings.DevelopmentId);
            if (!string.IsNullOrWhiteSpace(developmentId) && ShortID.TryParse(developmentId, out var developmentPageId))
            {
                return Sitecore.Context.Database.GetItem(developmentPageId.ToID());
            }
            return null;
        }

        /// <summary>
        /// If property has site code / plot code set up then method returns
        /// True - if header has full view video
        /// False - if header has anything other than a full view video (but does have somthing)
        /// Otherwise method returns null indicating that there is no dynamic property header set up
        /// </summary>
        /// <returns></returns>
        private static bool? PropertyHasDynamicSetup()
        {
            var propertyId = QueryStringsHelper.RequestQueryString(BumbleBeeScSettings.Constants.QueryStrings.PropertyId);

            var repo = GetPropertiesRepository();
            if (repo == null)
            {
                return null;
            }

            if (propertyId != null && ShortID.TryParse(propertyId, out var propertyPageId))
            {
                var propertyPage = Context.Database.GetItem(propertyPageId.ToID());

                if (propertyPage == null)
                {
                    return null;
                }

                var propertyHeaderItem = GetPropertyHeaderItem(propertyPage, repo);
                if (propertyHeaderItem != null)
                {
                    if (propertyHeaderItem.TemplateID.Equals(Templates.VideoHeader.ID))
                    {
                        return ((CheckboxField)propertyHeaderItem.Fields[Templates.VideoHeader.Fields.FullViewVideo]).Checked;
                    }
                    else
                    {
                        return false;
                    }
                }
            }
            return null;
        }

        private static Item GetPropertyHeaderItem(Item propertyPage, IPropertiesCommonRepository repo)
        {
            if (repo != null)
            {
                var headeritem = repo.GetPropertyHeader(propertyPage);
                if (headeritem != null && headeritem.Any())
                {
                    return headeritem[0];
                }
            }
            return null;
        }

        private static IPropertiesCommonRepository GetPropertiesRepository()
        {
            return DependencyResolver.Current.GetService<IPropertiesCommonRepository>();
        }

        private static IDynamicsPhasesSearchService GetDynamicsPhasesSearchService()
        {
            return DependencyResolver.Current.GetService<IDynamicsPhasesSearchService>();
        }
    }
}