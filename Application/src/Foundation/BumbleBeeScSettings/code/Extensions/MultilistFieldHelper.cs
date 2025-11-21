using BG.Foundation.Utilities.Extensions;
using BG.Foundation.Utilities.Utils;
using Sitecore.Data.Fields;
using Sitecore.Data.Items;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace BG.Foundation.BumbleBeeScSettings.Extensions
{
    public static class MultilistFieldHelper
    {
        internal static IRequestParser RestrictionsBasedIp { get; set; } = new RequestParser();

        public static IEnumerable<Item> GetAllowedItems(this MultilistField multilistField)
        {
            var items = multilistField.GetItems();
            var checkedItems = MapListOfAllowedItems(items);
            return checkedItems;
        }

        public static IEnumerable<Item> MapListOfAllowedItems(IEnumerable<Item> items)
        {
            var checkedItems = new List<Item>();
            var ip = RestrictionsBasedIp.GetIp();
            foreach (var listItem in items)
            {

                if (listItem.TemplateID.Equals(Templates.PageTemplatesIds.RedirectPageTemplateID))
                {
                    checkedItems.Add(listItem);
                    continue;
                }

                var checkPublic = listItem[Templates.PageTemplatesIds.Fields.Public];

                if (checkPublic != null && checkPublic == "1")
                {
                    checkedItems.Add(listItem);
                    continue;
                }

                var whiteList = GetWhiteListIp(listItem);

                var ipRegexRule = GetMatchedRegexRule(listItem, ip);

                if (whiteList.Contains(ip) || ipRegexRule)
                {
                    checkedItems.Add(listItem);
                }

            }
            return checkedItems;
        }

        public static bool IsItemAllowed(Item item)
        {
            var ip = RestrictionsBasedIp.GetIp();

            if (item.TemplateID.Equals(Templates.PageTemplatesIds.RedirectPageTemplateID))
            {
                return true;
            }

            var checkPublic = item[Templates.PageTemplatesIds.Fields.Public];

            if (checkPublic != null && checkPublic == "1")
            {
                return true;
            }

            var whiteList = GetWhiteListIp(item);

            var ipRegexRule = GetMatchedRegexRule(item, ip);

            return whiteList.Contains(ip) || ipRegexRule;
        }

        private static List<string> GetWhiteListIp(Item listItem)
        {
            var pageFieldValue = listItem[Templates.PageTemplatesIds.Fields.WhitelistIP];

            return !string.IsNullOrWhiteSpace(pageFieldValue) ? pageFieldValue.Split('|').ToList() : new List<string>();
        }

        private static bool GetMatchedRegexRule(Item listItem, string ip)
        {
            var pageFieldRegexValue = listItem[Templates.PageTemplatesIds.Fields.WhitelistIPRegexRule];

            if (string.IsNullOrWhiteSpace(pageFieldRegexValue))
            {
                return false;
            }

            var isRegexValid = RegexValidationHelper.VerifyRegEx(pageFieldRegexValue);

            if (!isRegexValid)
            {
                return false;
            }

            var rule = new Regex(pageFieldRegexValue);

            return ip != null && rule.IsMatch(ip);
        }
    }
}