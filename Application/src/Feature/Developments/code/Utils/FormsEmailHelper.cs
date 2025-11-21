using Sitecore.Data.Items;
using BG.Foundation.BumbleBeeScSettings.Extensions;

namespace BG.Feature.Developments.Utils
{
    public static class FormsEmailHelper
    {
        private static readonly string _forward = "/";
        public static Item GetEmailTemplateItem(string emailTemplate, string emailTemplateFolder, out bool isDefault)
        {
            isDefault = false;
            var root = Combine(Sitecore.Configuration.Settings.GetSetting(Constants.EmailTemplate.EmailTemplateRootData), emailTemplateFolder, emailTemplate);
            var item = ItemExtensions.GetItemByPath(root, false);
            if (item != null)
            {
                return item;
            }
            root = Combine(Sitecore.Configuration.Settings.GetSetting(Constants.EmailTemplate.EmailTemplateRootDataDefault), emailTemplate);
            isDefault = true;
            return ItemExtensions.GetItemByPath(root, false);
        }

        private static string Combine(string path1, string path2, string path3)
        {
            return path1.EndsWith(_forward) ? $"{path1}{Combine(path2, path3)}" : $"{path1}{_forward}{Combine(path2, path3)}";
        }

        private static string Combine(string path1, string path2)
        {
            return path1.EndsWith(_forward) ? $"{path1}{path2}" : $"{path1}{_forward}{path2}";
        }
    }
}