using Sitecore;
using Sitecore.Data.Fields;
using Sitecore.Rules;
using Sitecore.Rules.Conditions;
using System.Web;

namespace BG.Foundation.Common.Personalization
{
    public class C360MaintenanceMessaging<T> : WhenCondition<T> where T : RuleContext
    {
        protected override bool Execute(T ruleContext)
        {
            if (Context.Database.Name == Foundation.BumbleBeeScSettings.Constants.SitecoreTerms.Web)
            {
                var myHomePage = Context.Database.GetItem(Sitecore.Configuration.Settings.GetSetting(BG.Foundation.Utilities.Constants.SettingsItems.MyHomeItemPath));
                var C360Available = ((CheckboxField)myHomePage?.Fields[BG.Foundation.BaseTemplates.Templates.MyHomePage.Fields.C360Available])?.Checked;

                if (myHomePage != null && (!C360Available ?? false)
                    && HttpContext.Current.Request.RawUrl.Contains(Constants.MyHomePage.MyHomePageItem))
                {
                    return true;
                }
            }

            return false;
        }
    }
}