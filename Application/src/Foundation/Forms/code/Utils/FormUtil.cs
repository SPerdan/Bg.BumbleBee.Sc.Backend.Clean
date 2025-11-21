using BG.Foundation.BumbleBeeScSettings.Extensions;
using Sitecore.Data;

namespace BG.Foundation.Forms.Utils
{
    public static class FormUtil
    {
        public static string GetFormId(string id)
        {            
            if (ID.TryParse(id, out var itemId))
            {
                var item = ItemExtensions.GetItemById(itemId);
                while (item != null && item.TemplateID != Templates.Form.ID)
                {
                    item = ItemExtensions.GetItemById(item.ParentID);
                }
                return item != null ? item.ID.ToString().Replace("{", string.Empty).Replace("}", string.Empty).ToLower() : id;
            }
            return id;
        }
    }
}