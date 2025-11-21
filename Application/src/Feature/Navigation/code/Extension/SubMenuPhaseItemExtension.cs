using Sitecore.Data;
using Sitecore.Data.Fields;
using Sitecore.Data.Items;
using Sitecore.Links;
using System.Collections.Generic;
using System.Linq;
using static BG.Foundation.BumbleBeeScSettings.Constants;

namespace BG.Feature.Navigation.Extension
{
    public static class SubMenuPhaseItemExtension
    {
        public static string GetLinkForPhaseMenuItems(this Item item, Item development,
            IEnumerable<ID> phasePageSettings,
            IEnumerable<ID> developmentPageSettings)
        {
            if (item.HasChildren)
            {
                return string.Empty;
            }

            if (item.Template.ID.Equals(Templates.SubmenuItemsTemplates.LabelItemsTemplate))
            {
                return GetLinkFromLabelItem(item, phasePageSettings);
            }

            if (item.Template.ID.Equals(Templates.SubmenuItemsTemplates.LinkedMenuItemTemplate) &&
                developmentPageSettings != null &&
                item.Fields[Templates.LinkMenuItem.Fields.LinkedMenuItem].HasValue)
            {
                return GetLinkFromLinkedMenuItem(item, development, developmentPageSettings);
            }

            return string.Empty;
        }

        private static string GetLinkFromLinkedMenuItem(Item item, Item development, IEnumerable<ID> developmentPageSettings)
        {
            var pageSettings = developmentPageSettings.ToList();

            if (!pageSettings.Any())
            {
                return string.Empty;
            }

            ReferenceField linkedMenuField = item.Fields[Templates.LinkMenuItem.Fields.LinkedMenuItem];

            var linkedMenuItem = linkedMenuField?.TargetItem;

            if (linkedMenuItem == null
                || (ID.IsNullOrEmpty(
                        pageSettings.FirstOrDefault(itemId => itemId.Equals(linkedMenuItem.ID))) &&
                    !linkedMenuItem.HasChildren))
            {
                return string.Empty;
            }

            if (!linkedMenuItem.HasChildren)
            {
                return LinkManager.GetItemUrl(development,
                           new UrlOptions()
                           {
                               LanguageEmbedding = LanguageEmbedding.Never
                           })
                       + "#" + AnchorLinks.AnchorPrefix +
                       linkedMenuItem.ID.ToShortID();
            }

            return LinkManager.GetItemUrl(development,
                new UrlOptions()
                {
                    LanguageEmbedding = LanguageEmbedding.Never
                });
        }

        private static string GetLinkFromLabelItem(Item item, IEnumerable<ID> phasePageSettings)
        {
            if (phasePageSettings == null)
            {
                return string.Empty;
            }

            var pageSettings = phasePageSettings.ToList();

            if (!pageSettings.Any())
            {
                return string.Empty;
            }

            var itemMenuId = pageSettings.FirstOrDefault(itemId => itemId.Equals(item.ID));

            if (ID.IsNullOrEmpty(itemMenuId))
            {
                return string.Empty;
            }

            var itmMenu = item.Database.GetItem(itemMenuId);

            return "#" + AnchorLinks.AnchorPrefix + itmMenu.ID.ToShortID();
        }
    }
}
