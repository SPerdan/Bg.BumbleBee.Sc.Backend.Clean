using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.SessionManager.Services;
using log4net;
using Sitecore;
using Sitecore.Data.Fields;
using Sitecore.Data.Items;
using System.Web.Mvc;
using static System.Web.HttpContext;

namespace BG.Foundation.Common.Helpers
{
    public static class DeveloperLogHelper
    {
        private static ISessionManagerService _sessionManagerService;

        public static void Log(string s)
        {
            GetLogger()?.Debug(s);
        }

        public static void Info(string s)
        {
            if (WriteDeveloperLog())
            {
                GetLogger()?.Info(s);
            }
        }

        public static void Error(string s)
        {
            if (WriteDeveloperLog())
            {
                GetLogger()?.Error(s);
            }
        }

        public static void Debug(string s)
        {
            if (WriteDeveloperLog())
            {
                GetLogger()?.Debug(s);
            }
        }

        public static void Warn(string s)
        {
            if (WriteDeveloperLog())
            {
                GetLogger()?.Warn(s);
            }
        }

        private static ILog GetLogger()
        {
            var log = Sitecore.Diagnostics.LoggerFactory.GetLogger("Developer");
            return log;
        }

        private static bool WriteDeveloperLog()
        {
            if (Current == null)
            {
                return false;
            }

            Item groupWebsite = null;

            if (Context.Site != null && Context.Site.ContentStartPath != null)
            {
                groupWebsite = ItemExtensions.GetItemByPath(Context.Site.ContentStartPath, false);
            }

            if (groupWebsite == null || !((CheckboxField)groupWebsite.Fields[Templates.DeveloperLog.Fields.EnableDeveloperLog]).Checked)
            {
                return false;
            }

            if (_sessionManagerService == null)
            {
                _sessionManagerService = DependencyResolver.Current.GetService<ISessionManagerService>();
            }

            var param = QueryStringsManager.Utils.QueryStringsHelper.RequestQueryString(Constants.DeveloperLog.Param.Name);
            if (!string.IsNullOrEmpty(param))
            {
                if (bool.TryParse(param, out var value) && value)
                {
                    bool? b = true;
                    _sessionManagerService.SetSessionValue(ref b, Constants.DeveloperLog.SessionVariable.Name);
                    return true;
                }
                else
                {
                    _sessionManagerService.RemoveSessionValue(Constants.DeveloperLog.SessionVariable.Name);
                    return false;
                }
            }

            if (_sessionManagerService != null)
            {
                var sessionValue = _sessionManagerService.GetSessionValue<bool?>(Constants.DeveloperLog.SessionVariable.Name);
                if (sessionValue.HasValue && sessionValue.Value)
                {
                    return true;
                }
            }

            return false;
        }
    }
}