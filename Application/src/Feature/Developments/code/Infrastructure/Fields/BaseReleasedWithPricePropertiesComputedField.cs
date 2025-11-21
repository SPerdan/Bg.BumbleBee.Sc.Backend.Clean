using BG.Feature.Developments.Models.PropertiesSearch;
using BG.Feature.Developments.Services;
using BG.Feature.Developments.Utils;
using Sitecore;
using Sitecore.ContentSearch;
using Sitecore.ContentSearch.ComputedFields;
using Sitecore.Data.Fields;
using Sitecore.Data.Items;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace BG.Feature.Developments.Infrastructure.Fields
{

    public class BaseReleasedWithPricePropertiesComputedField : AbstractComputedIndexField
    {
        private IPropertiesSearchService PropertiesSearchService { get; set; }

        public BaseReleasedWithPricePropertiesComputedField()
        {
            PropertiesSearchService = DependencyResolver.Current.GetService<IPropertiesSearchService>();
        }

        public override object ComputeFieldValue(IIndexable indexable)
        {
            Item developmentItem = (indexable as SitecoreIndexableItem);

            if (developmentItem == null || developmentItem.TemplateID != Templates.Pages.DevelopmentPage.ID)
            {
                return null;
            }

            Context.Database = developmentItem.Database;

            CheckboxField completedStatus = developmentItem.Fields[Templates.Pages.DevelopmentPage.Fields.Completed];
            if (!completedStatus.Checked)
            {
                var query = Helper.GetPropertiesQuery(developmentItem);
                query.HasShowPrice = true;
                query.IsReleaseToInternet = true;
                if (string.IsNullOrWhiteSpace(query.DevelopmentId))
                {
                    return null;
                }

                if (PropertiesSearchService == null)
                {
                    PropertiesSearchService = new PropertiesSearchService();
                }

                return PropertiesSearchService.SearchProperties(query).ToList();
            }

            return new List<PropertyItem>();
        }
    }
}