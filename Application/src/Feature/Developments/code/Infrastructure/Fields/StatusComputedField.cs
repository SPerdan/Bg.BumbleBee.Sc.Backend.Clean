using BG.Feature.Developments.Services;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using Sitecore.Configuration;
using Sitecore.ContentSearch;
using Sitecore.ContentSearch.ComputedFields;
using Sitecore.Data.Fields;
using Sitecore.Data.Items;
using System.Linq;
using System.Web.Mvc;

namespace BG.Feature.Developments.Infrastructure.Fields
{
    public class StatusComputedField : AbstractComputedIndexField
    {
        private IPropertiesSearchService PropertiesSearchService { get; set; }

        public StatusComputedField()
        {
            PropertiesSearchService = DependencyResolver.Current.GetService<IPropertiesSearchService>();
        }

        public override object ComputeFieldValue(IIndexable indexable)
        {
            Item pageItem = (indexable as SitecoreIndexableItem);

            if (pageItem == null || (pageItem.TemplateID != Templates.Pages.DevelopmentPage.ID &&
                                     pageItem.TemplateID != Templates.Pages.PhasePage.ID))
            {
                return null;
            }

            Sitecore.Context.Database = pageItem.Database;

            if (pageItem.TemplateID == Templates.Pages.DevelopmentPage.ID)
            {
                //check for Completed status
                CheckboxField checkCompleteStatus =
                    pageItem.Fields[Templates.Pages.DevelopmentPage.Fields.Completed];
                if (checkCompleteStatus.Checked)
                {
                    return GetStatusValue(Constants.DevelopmentStatus.Completed);
                }
            }

            var query = Utils.Helper.GetPropertiesQuery(pageItem);
            query.IsReleaseToInternet = true;
            if (string.IsNullOrWhiteSpace(query.DevelopmentId) && string.IsNullOrWhiteSpace(query.PhaseId))
            {
                return string.Empty;
            }

            if (PropertiesSearchService == null)
            {
                PropertiesSearchService = new PropertiesSearchService();
            }

            var searchResults = PropertiesSearchService.SearchProperties(query).ToList();

            if (!searchResults.Any())
            {
                return GetStatusValue(Constants.DevelopmentStatus.Forthcoming);
            }


            //readyToMove status
            var readyToMove = searchResults.Any(p =>
                p.PropertyEstimatedCompletionFrom == Constants.Property.EstimatedCompletionStatus);
            if (pageItem.TemplateID == Templates.Pages.DevelopmentPage.ID && readyToMove)
            {
                return GetStatusValue(Constants.DevelopmentStatus.ReadyToMove);
            }

            //Available status
            return GetStatusValue(Constants.DevelopmentStatus.Available);

        }

        private static string GetStatusValue(string developmentStatus)
        {
            var statusItem =
                ItemExtensions.GetItemByPath(Settings.GetSetting(developmentStatus), false);
            return statusItem.Fields[Templates.Status.Fields.Value].Value;
        }
    }
}