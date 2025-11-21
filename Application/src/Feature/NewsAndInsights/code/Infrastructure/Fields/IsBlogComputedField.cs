using Sitecore.ContentSearch;
using Sitecore.ContentSearch.ComputedFields;
using Sitecore.Data.Fields;
using Sitecore.Data.Items;

namespace BG.Feature.NewsAndInsights.Infrastructure.Fields
{
    public class IsBlogComputedField : AbstractComputedIndexField
    {
        public override object ComputeFieldValue(IIndexable indexable)
        {
            Item item = (indexable as SitecoreIndexableItem);

            if (item == null || item.TemplateID != Templates.BlogPage.ID)
            {
                return false;
            }

            CheckboxField chkBlog = item.Fields[Templates.BlogPage.Fields.IsBlog];

            return chkBlog.Checked;
        }
    }
}