using Sitecore.Diagnostics;
using System;

namespace BG.Foundation.BumbleBeeScSettings.CustomRulesForItems
{
    public abstract class BaseItemVersionRuleAction<T> : Sitecore.Rules.Actions.RuleAction<T> where T : Sitecore.Rules.RuleContext
    {
        private int _minVersions;

        /// <summary>
        /// Gets or sets a value that indicates 
        /// the minimum number of versions to retain. 
        /// Set by rule parameters, or defaults to 30. 
        /// </summary>
        public int MinVersions
        {
            get => _minVersions < 1 ? 10 : _minVersions;

            set => _minVersions = value;
        }

       /// <summary>
        /// Apply the rule.
        /// </summary>
        /// <param name="ruleContext">Rule processing context.</param>
        public override void Apply(T ruleContext)
        {
            Assert.ArgumentNotNull(ruleContext, "ruleContext");
            Assert.ArgumentNotNull(ruleContext.Item, "ruleContext.Item");

            // for each language available in the item
            foreach (var lang in ruleContext.Item.Languages)
            {
                var item = ruleContext.Item.Database.GetItem(
                  ruleContext.Item.ID,
                  lang);

                if (item == null || item.IsFallback)
                {
                    continue;
                }

                // to prevent the while loop from reaching MinVersions,
                // only process this number of items
                var limit = item.Versions.Count - this.MinVersions;
                var i = 0;

                while (item.Versions.Count > this.MinVersions && i < limit)
                {
                    var version = item.Versions.GetVersions()[i++];
                    Assert.IsNotNull(version, "version");
                    this.HandleVersion(version);
                }
            }
        }

        /// <summary>
        /// Classes that derive from this abstract base class
        /// implement this method to remove versions.
        /// </summary>
        /// <param name="version">The version to process.</param>
        public abstract void HandleVersion(Sitecore.Data.Items.Item version);
    }
}