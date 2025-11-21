using Sitecore.Diagnostics;

namespace BG.Foundation.BumbleBeeScSettings.CustomRulesForItems
{

    /// <summary>
    /// Rules engine action that deletes old versions of items.
    /// </summary>
    public class DeleteOldItemVersionsRuleAction<T> : BaseItemVersionRuleAction<T> where T : Sitecore.Rules.RuleContext
    {
        /// <summary>
        /// Deletes the old version.
        /// </summary>
        /// <param name="version">The old version to delete.</param>
        public override void HandleVersion(Sitecore.Data.Items.Item version)
        {
            Assert.ArgumentNotNull(version, "version");
            Sitecore.Diagnostics.Log.Audit(
              this,
              "Delete version : {0}",
              new string[] { Sitecore.Diagnostics.AuditFormatter.FormatItem(version) });
            version.Versions.RemoveVersion();
        }
    }

    
}