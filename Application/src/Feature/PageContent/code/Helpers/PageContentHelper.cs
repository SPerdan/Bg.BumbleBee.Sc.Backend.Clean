using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.BumbleBeeScSettings.Models;
using BG.Foundation.Dictionary.Helpers;
using BG.Foundation.Utilities.Extensions;
using Sitecore;
using Sitecore.Data;
using Sitecore.Data.Fields;
using Sitecore.Data.Items;
using Sitecore.Mvc.Presentation;
using System.Collections.Generic;

namespace BG.Feature.PageContent.Helpers
{
    public static class PageContentHelper
    {
        /// <summary>
        /// Generic method returns string value from an item referenced by field Id.
        /// </summary>
        /// <param name="item"></param>
        /// <param name="fieldId"></param>
        /// <returns>Value of caption text dictionary item or empty string if null</returns>
        public static string GetCaptionText(Item item, ID fieldId)
        {
            var field = item.Fields[fieldId];
            if (field == null)
                return string.Empty;
            return field.ToString();
        }


        /// <summary>
        /// Get the find out more text from dictionary.
        /// If the result is > 30 characters then the return value is truncated to the first 30 characters to prevent any styling issues on the
        /// Group homepage.
        /// </summary>
        /// <param name="dictionaryPath"></param>
        /// <returns>Value of Find Out More dictionary. Return string is limited to first 30 characters</returns>
        public static string GetFindOutMoreText()
        {
            var value = DictionaryHelper.Dictionary($"{Constants.ImageCarouselDictionaryKey}/FindOutMore", "Find Out More");
            return (value.Length > 30) ? value.Substring(0, 30) : value;
        }

        /// <summary>
        /// Returns the link property of a carousel image item or empty string if null.
        /// <summary>
        /// </summary>
        /// <param name="item"></param>
        /// <param name="fieldId"></param>
        /// <returns>URL or empty string</returns>
        public static string GetLinkUrl(Item item, ID fieldId)
        {
            var generalLink = item.LinkFieldUrl(fieldId);
            return !string.IsNullOrEmpty(generalLink) ? generalLink : string.Empty;
        }

        /// <summary>
        /// Returns the boolean value of the Show Caption carousel image property or false if null.
        /// </summary>
        /// <param name="item"></param>
        /// <returns>Boiolean value of the Show Caption checkbox. Defaults to false.</returns>
        public static bool ShowCaption(Item item, ID fieldId)
        {
            var field = item.Fields[fieldId];
            if (field == null)
                return false;
            CheckboxField ckb = field;
            return ckb.Checked;
        }

        /// <summary>
        /// Returns the image URL string or empty string if null.
        /// </summary>
        /// <param name="item"></param>
        /// <param name="fieldId"></param>
        /// <returns>URL from image or an empty string</returns>
        public static string GetIconImage(Item item, ID fieldId)
        {
            var image = GetImage(item, fieldId);
            if (image == null)
                return string.Empty;
            return image.Path;
        }

        /// <summary>
        /// Return the image alternate text. Returns empty string if null value returned from Sitecore.
        /// </summary>
        /// <param name="item"></param>
        /// <param name="fieldId"></param>
        /// <returns>Alt text from image or empty string</returns>
        public static string GetImageAltText(Item item, ID fieldId)
        {
            var image = GetImage(item, fieldId);
            if (image == null)
                return string.Empty;
            return image.Alt;
        }

        /// <summary>
        /// Converts an item name into a class name that can be used in the Generic container.
        /// An item name in Sitecore can basically be A-Z, a-z, 9-0, space and a few special characters, such as underscore (_), dash (-), dollar-sign ($) and star (*).
        /// Method uses a generic string extension method to replace spaces, $ and * from the item name and return the result.
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public static string GetGenericContainerClassName(string str = "")
        {
            var dict = new Dictionary<string, string>() { { " ","-" }, { "$", "-" }, { "*", "-" } };
            return str.ReplaceStringKeyValuePairs(dict)?.ToLower();
        }

        /// <summary>
        /// Get image by item and field Id
        /// </summary>
        /// <param name="item"></param>
        /// <param name="fieldId"></param>
        /// <returns>Image</returns>
        private static Image GetImage(Item item, ID fieldId)
        {
            return MediaItemHelper.GetImageData(item, fieldId);
        }

        public static string AppendDevelopmentPhaseName(string title, RenderingModel model)
        {
            var isDevelopmenbtOrPhase = model.PageItem.TemplateID == Templates.Pages.DevelopmentPage.ID || model.PageItem.TemplateID == Templates.Pages.PhasePage.ID;
            if (isDevelopmenbtOrPhase && model.Item.ID == Constants.SitecoreItems.PropertiesParagraphId)
            {
                ID id;
                if (Context.Item.TemplateID == Templates.Pages.DevelopmentPage.ID)
                {
                    id = Templates.Pages.DevelopmentPage.Fields.PageTitle;
                }
                else
                {
                    id = Templates.Pages.PhasePage.Fields.Title;
                }
    
                var name = Context.Item[id];
                if (!string.IsNullOrEmpty(name))
                {
                    title = $"{title} in {name}";
                }
            }
            return title;
        }
    }
}