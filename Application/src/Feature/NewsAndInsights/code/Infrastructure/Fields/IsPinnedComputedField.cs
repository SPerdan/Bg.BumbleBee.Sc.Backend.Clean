using Sitecore.ContentSearch;
using Sitecore.ContentSearch.ComputedFields;
using Sitecore.Data;
using Sitecore.Data.Fields;
using Sitecore.Data.Items;

namespace BG.Feature.NewsAndInsights.Infrastructure.Fields
{
    public class IsPinnedComputedField : AbstractComputedIndexField
    {
        public override object ComputeFieldValue(IIndexable indexable)
        {
            Item item = (indexable as SitecoreIndexableItem);

            if (item == null || (item.TemplateID != Templates.NewsArticle.ID && item.TemplateID != Templates.InspirationArticle.ID && item.TemplateID != Templates.BlogPage.ID))
            {
                return false;
            }

            ID fieldTemplate;

            if (item.TemplateID == Templates.NewsArticle.ID)
            {
                fieldTemplate = Templates.NewsArticle.Fields.IsPinned;
            }
            else if (item.TemplateID == Templates.InspirationArticle.ID)
            {
                fieldTemplate = Templates.InspirationArticle.Fields.IsPinned;
            } else
            {
                fieldTemplate = Templates.BlogPage.Fields.IsPinned;
            }

            CheckboxField chkPinned = item.Fields[fieldTemplate];

            return chkPinned.Checked;
        }
    }
}