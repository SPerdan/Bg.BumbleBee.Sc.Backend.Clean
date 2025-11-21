using BG.Foundation.BumbleBeeScSettings.Models;
using Sitecore.Data;
using Sitecore.Data.Items;
using Sitecore.Globalization;

namespace BG.Foundation.BumbleBeeScSettings.Repositories
{
    public class SitecoreRepository : ISitecoreRepository
    {
        public Item CreateItem(BaseItemModel item, Language language)
        {
            return CreateItem(item.ItemName, item.TemplateId, item.ParentId, language);
        }

        public Item CreateItem(string itemName, ID templateId, ID parentItemId, Language language)
        {
            if (string.IsNullOrEmpty(itemName) || ID.IsNullOrEmpty(templateId) || ID.IsNullOrEmpty(parentItemId) || language == null)
            {
                return null;
            }

            var parent = Sitecore.Context.Database.GetItem(parentItemId, language);
            var template = Sitecore.Context.Database.GetTemplate(templateId);
            var validItemName = ItemUtil.ProposeValidItemName(itemName);

            if (parent == null || template == null)
            {
                return null;
            }

            using (new Sitecore.SecurityModel.SecurityDisabler())
            {
                return parent.Add(validItemName, template);
            }
        }
    }
}