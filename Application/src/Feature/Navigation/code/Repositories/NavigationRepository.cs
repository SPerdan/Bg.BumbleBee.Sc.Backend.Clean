using BG.Foundation.BumbleBeeScSettings.Extensions;
using Sitecore;
using Sitecore.Data;
using Sitecore.Data.Fields;
using Sitecore.Data.Items;
using Sitecore.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BG.Feature.Navigation.Repositories
{
    public class NavigationRepository : INavigationRepository
    {

        /// <summary>
        /// Used for developments,phases, properties and commercial units
        /// </summary>
        /// <param name="submenuSettingPath"></param>
        /// <returns></returns>
        public Item GetSubmenuDataSourceItem(string submenuSettingPath)
        {
            Item dataSource = null;

            try
            {
                dataSource = ItemExtensions.GetItemByPath(submenuSettingPath);
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex, this);
            }

            return dataSource;
        }

        public IEnumerable<ID> GetMenuItemsSettingsFromPageRenderings(Item developmentPage)
        {
            var result = new List<ID>();

            try
            {
                var renderings = developmentPage.Visualization.GetRenderings(Context.Device, false);

                if (renderings != null)
                {
                    foreach (var renderingRef in renderings)
                    {
                        var parametersAsString = renderingRef.Settings.Parameters;

                        if (string.IsNullOrWhiteSpace(parametersAsString))
                        {
                            continue;
                        }

                        var parameters = HttpUtility.ParseQueryString(parametersAsString);

                        if (parameters.Count <= 0)
                        {
                            continue;
                        }

                        var linkedMenuItemId = parameters.GetValues("LinkMenuItem")?.FirstOrDefault();

                        if (!string.IsNullOrWhiteSpace(linkedMenuItemId))
                        {
                            result.Add(new ID(linkedMenuItemId));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex, this);
            }

            return result;
        }

        public IEnumerable<Item> GetMobileMenuItems(Item rootItem)
        {
	        var mobileItems = new List<Item>();
	        if (rootItem != null)
	        {
		        foreach (Item item in rootItem.GetChildren())
		        {
			        mobileItems.Add(item);
			        foreach (Item subChild in item.GetChildren())
			        {
				        mobileItems.Add(subChild);
			        }
		        }
            }

	        return mobileItems;
        }

        public string GetDevelopmentPhoneNumber(Item development)
        {
            return development.Fields[Templates.CallTracking.Fields.PhoneNumber]?.Value;
        }

        public IEnumerable<Item> GetItemsFromNavigationSettings()
        {
            try
            {
                var settingsItem = ItemExtensions.GetRenderingDataSourceItem();

                MultilistField multiListItems = settingsItem.Fields[Templates.NavigationSettings.ID];

                return multiListItems.GetAllowedItems();
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex, this);
            }

            return new List<Item>();
        }

        public IEnumerable<Item> GetBreadcrumbItems(Item rootItem, Item currentItem, bool isSpecialItem = false)
        {
            var items = new List<Item>();
            try
            {
                if (rootItem == null || currentItem == null)
                {
                    return items;
                }

                items = currentItem.Axes.GetAncestors()
                    .SkipWhile(item => item.ID != rootItem.ID)
                    .Where(item => item.TemplateID != Foundation.BaseTemplates.Templates.Folders.NewsYearFolder 
                                   && item.TemplateID != Foundation.BaseTemplates.Templates.Folders.Folder
                                   && item.TemplateID != Foundation.BaseTemplates.Templates.Folders.PropertiesFolder
                                   && item.TemplateID != Foundation.BaseTemplates.Templates.Folders.ConstructionProgressArticleYearFolder
                                   && item.TemplateID != Foundation.BaseTemplates.Templates.SitecoreTemplates.Bucket
                                   && item.TemplateID != Foundation.BaseTemplates.Templates.MyHomePage.ID)
                    .ToList();

                items.Add(currentItem);

                //if true, it means it is a MyHomePlusPropertyDetailsPage item which is dynamic and needs to be added in the list
                if (isSpecialItem)
                {
                    items.Add(Context.Item);
                }

                return items;
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex, this);
            }

            return new List<Item>();
        }

        public Item GetMyHomePlusRootItem(Item currentItem)
        {
            try
            {
                return currentItem.Axes.GetAncestors().FirstOrDefault(item => 
                    item.TemplateID == Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusDevelopmentsPage);
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex, this);
            }

            return null;
        }
    }
}