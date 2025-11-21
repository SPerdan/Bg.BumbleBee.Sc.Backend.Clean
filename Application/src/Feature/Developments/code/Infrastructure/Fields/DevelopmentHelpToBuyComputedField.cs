using BG.Feature.Developments.Services;
using BG.Feature.Developments.Utils;
using Sitecore;
using Sitecore.ContentSearch;
using Sitecore.ContentSearch.ComputedFields;
using Sitecore.Data.Items;
using System.Linq;
using System.Web.Mvc;

namespace BG.Feature.Developments.Infrastructure.Fields
{
    public class DevelopmentHelpToBuyComputedField : AbstractComputedIndexField
    {
        private IPropertiesSearchService PropertiesSearchService { get; set; }

        public DevelopmentHelpToBuyComputedField()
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
            var query = Helper.GetPropertiesQuery(developmentItem);
            query.HasShowPrice = true;
            query.IsReleaseToInternet = true;
            query.HelpToBuy = "Yes";
            if (PropertiesSearchService == null)
            {
                PropertiesSearchService = new PropertiesSearchService();
            }
            var propertiesSearchedList = PropertiesSearchService.SearchProperties(query).ToList();
            if (propertiesSearchedList.Any())
            {
                return propertiesSearchedList.Any();
            }
            return false;
        }
    }
}