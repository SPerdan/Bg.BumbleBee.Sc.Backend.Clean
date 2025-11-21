using Sitecore.Data;
using Sitecore.Mvc.Extensions;
using Sitecore.Mvc.Presentation;

namespace BG.Foundation.BumbleBeeScSettings.Extensions
{
    public static class RenderingParametersHelper
    {
        public static string GetValue(string fieldName, bool hasReferenceItem = true, string defaultValue = "")
        {
            var rendering = RenderingContext.CurrentOrNull?.Rendering;

            if (rendering == null)
            {
                return null;
            }

            var renderingParam = rendering.Parameters[fieldName].ValueOrEmpty();

            if (!hasReferenceItem)
            {
                return !string.IsNullOrWhiteSpace(renderingParam) ? renderingParam : defaultValue;
            }

            if (!string.IsNullOrWhiteSpace(renderingParam))
            {
                var value = Sitecore.Context.Database.GetItem(renderingParam)["Value"];
                return !string.IsNullOrWhiteSpace(value) ? value : defaultValue;
            }

            return  defaultValue;
        }

        public static string GetAnchorValue()
        {
            var settingsValue = GetValue(BaseTemplates.Templates.SubmenuSettings.Fields.LinkMenuItem_FieldName, false);
            if (!string.IsNullOrEmpty(settingsValue) && ID.TryParse(settingsValue, out ID menuItemId))
            {
                var submenuItem = Sitecore.Context.Database.GetItem(menuItemId);
                string anchorValue = (submenuItem != null) ? Constants.AnchorLinks.AnchorPrefix + submenuItem.ID.ToShortID().ToString() : string.Empty;
                return anchorValue;
            }

            return string.Empty;
        }

        public static string GetItemsToBeDisplayed(string defaultItemsToBeDisplayed)
        {
            var itemsToBeDisplayed = GetValue(BaseTemplates.Templates.ItemsToBeDisplayedAndSlideby.Fields.ItemsToBeDisplayed_FieldName);

            return !string.IsNullOrWhiteSpace(itemsToBeDisplayed) ? itemsToBeDisplayed : defaultItemsToBeDisplayed;
        }

        public static string GetItemsToBeSlideby(string defaultItemsToBeSlideby)
        {
            var itemsToBeSlideby = GetValue(BaseTemplates.Templates.ItemsToBeDisplayedAndSlideby.Fields.ItemsToBeSlideby_FieldName);

            return !string.IsNullOrWhiteSpace(itemsToBeSlideby) ? itemsToBeSlideby : defaultItemsToBeSlideby;
        }

        public static string GetColumnCount(string DefaultColumnCount)
        {
            var columnCount = GetValue(BaseTemplates.Templates.ColumnCount.Fields.ColumnCountDropListFieldName, false);

            return !string.IsNullOrWhiteSpace(columnCount) ? columnCount : DefaultColumnCount;
        }

    }
}