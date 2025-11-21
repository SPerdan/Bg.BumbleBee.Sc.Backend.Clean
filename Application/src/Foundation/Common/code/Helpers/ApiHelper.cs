using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.Utilities.Utils;
using Sitecore;
using Sitecore.Data.Items;
using System;

namespace BG.Foundation.Common.Helpers
{
    public static class ApiHelper
    {
        internal static IRequestParser RestrictionsBasedIp { get; set; } = new RequestParser();
        
        public static bool Proceed(string userName, string hashKey)
        {
            if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(hashKey))
            {
                return false;
            }

            var ipAddress = RestrictionsBasedIp.GetIp();
            if (string.IsNullOrEmpty(ipAddress))
            {
                return false;
            }

            Item groupWebsite = null;

            if (Context.Site != null && Context.Site.ContentStartPath != null)
            {
                groupWebsite = ItemExtensions.GetItemByPath(Context.Site.ContentStartPath, false);
            }

            if (groupWebsite == null)
            {
                return false;
            }

            var groupItem = new
            {
                ipAddresses = groupWebsite[Templates.APISettings.Fields.IpAddresses],
                hashKey = groupWebsite[Templates.APISettings.Fields.HashKey],
                userName = groupWebsite[Templates.APISettings.Fields.Username]
            };

            if (string.IsNullOrWhiteSpace(groupItem.ipAddresses) || string.IsNullOrWhiteSpace(groupItem.hashKey) || string.IsNullOrWhiteSpace(userName))
            {
                return false;
            }

            if (!Array.Exists(groupItem.ipAddresses.Split(','), element => element.Equals(ipAddress)))
            {
                return false;
            }

            if (!userName.Equals(groupItem.userName, StringComparison.CurrentCultureIgnoreCase) || !hashKey.Equals(groupItem.hashKey, StringComparison.CurrentCultureIgnoreCase))
            {
                return false;
            }

            return true;
        }
    }
}