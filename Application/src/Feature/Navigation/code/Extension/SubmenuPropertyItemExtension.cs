using Sitecore.Data;
using Sitecore.Data.Fields;
using Sitecore.Data.Items;
using Sitecore.Links;
using System.Collections.Generic;
using System.Linq;
using static BG.Foundation.BumbleBeeScSettings.Constants;

namespace BG.Feature.Navigation.Extension
{
    public static class SubmenuPropertyItemExtension
    {
        public static string GetLinkForPropertyMenuItems(this Item item, Item development, IEnumerable<ID> developmentPageSettings)
        {
            string result = string.Empty;

            if (item.Template.ID.Equals(Templates.SubmenuItemsTemplates.LinkedMenuItemTemplate))
            {
                if (!developmentPageSettings.Any())
                {
                    return result;
                }

                if (!item.Fields[Templates.LinkMenuItem.Fields.LinkedMenuItem].HasValue)
                {
                    return result;
                }

                ReferenceField linkedMenuField = item.Fields[Templates.LinkMenuItem.Fields.LinkedMenuItem];
                if (linkedMenuField?.TargetItem == null)
                {
                    return result;
                }

                var linkedMenuItem = linkedMenuField.TargetItem;
                if (linkedMenuItem == null || (ID.IsNullOrEmpty(
                                                   developmentPageSettings.FirstOrDefault(itemId =>
                                                       itemId.Equals(linkedMenuItem.ID))) &&
                                               !linkedMenuItem.HasChildren))
                {
                    return result;
                }

                if (!linkedMenuItem.HasChildren)
                {
                    result = LinkManager.GetItemUrl(development,
                                 new UrlOptions()
                                 {
                                     LanguageEmbedding = LanguageEmbedding.Never
                                 })
                             + "#" + AnchorLinks.AnchorPrefix + linkedMenuItem.ID.ToShortID().ToString();
                }
                else
                {
                    result = LinkManager.GetItemUrl(development,
                        new UrlOptions()
                        {
                            LanguageEmbedding = LanguageEmbedding.Never
                        });
                }

                return result;
            }
            else if (item.Template.ID.Equals(Templates.SubmenuItemsTemplates.SimpleMenuItemTemplate))
            {
                if (item.ID == Templates.NavigationSettings.Fields.PropertyPageSubMenuItemRI)
                {
                    result = "#" + AnchorLinks.AnchorPrefix + item.ID.ToShortID().ToString();
                }
            }

            return result;
        }

    }
}