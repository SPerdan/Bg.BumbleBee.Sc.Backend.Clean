using Sitecore.Buckets.Rules.Bucketing;
using Sitecore.Rules.Actions;

namespace BG.Foundation.BumbleBeeScSettings.Buckets.CustomBucketsAction
{
    public class KeepParentChildRelation<T> : RuleAction<T> where T : BucketingRuleContext
    {
        public override void Apply(T ruleContext)
        {

            ruleContext.ResolvedPath = Constants.CustomBucketsFolders.MyHomePropertiesBuckets;
        }
    }
}