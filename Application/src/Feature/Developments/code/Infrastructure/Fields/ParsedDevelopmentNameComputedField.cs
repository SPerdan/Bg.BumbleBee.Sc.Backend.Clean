using Sitecore.ContentSearch;
using Sitecore.ContentSearch.ComputedFields;
using Sitecore.Data.Items;
using System;
using System.Text.RegularExpressions;
using BG.Foundation.Utilities.Extensions;

namespace BG.Feature.Developments.Infrastructure.Fields
{
    public class ParsedDevelopmentNameComputedField : AbstractComputedIndexField
    {
        public override object ComputeFieldValue(IIndexable indexable)
        {
            Item pageItem = (indexable as SitecoreIndexableItem);

            if (pageItem == null || pageItem.TemplateID != Templates.Pages.DevelopmentPage.ID)
            {
                return null;
            }

            return pageItem.Fields[Templates.Pages.DevelopmentsPage.Fields.PageTitle].Value.RemoveNonAlphaNumerics();
        }
    }
}