using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BG.Project.BGWebsite.Utils
{
    public static class LoggedInUserState
    {
        public static bool IsUserLoggedIn()
        {
            var isLoggedIn = false; 

            try
            {

                var isMHPUser = Sitecore.Context.User.IsInRole(Sitecore.Security.Accounts.Role.FromName(Sitecore.Configuration.Settings.GetSetting(BG.Foundation.Utilities.Constants.SettingsItems.MhpUserRole)));

                var isMHUser = Sitecore.Context.User.IsInRole(Sitecore.Security.Accounts.Role.FromName(Sitecore.Configuration.Settings.GetSetting(BG.Foundation.Utilities.Constants.SettingsItems.MhUserRole)));
                if (isMHUser || isMHPUser)
                {
                    isLoggedIn = true;
                }
            }
            catch
            {
                isLoggedIn = true; // to load full css if check errored
            }

            return isLoggedIn;
        }

        public static bool IsMyHomeInURL()
        {
            var isInUrl = false;
            var path = Sitecore.Web.WebUtil.GetRawUrl();
            var match = System.Text.RegularExpressions.Regex.Match(path, @"\/my-home\/");
            if (match.Success)
            {
                isInUrl = true;
            }
            return isInUrl;
        }
    }
}