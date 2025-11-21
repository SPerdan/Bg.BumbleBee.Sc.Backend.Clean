using BG.Feature.Developments.Models.DevelopmentsSearch;
using Sitecore.ContentSearch;
using System;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Developments.Models.PropertiesSearch
{
    [ExcludeFromCodeCoverage]
    public class PropertiesSearchResultItem : BaseSearchResultItem
    {
        [IndexField(Constants.IndexFields.DevelopmentId)]
        public string DevelopmentId { get; set; }

        [IndexField(Constants.IndexFields.PropertyId)]
        public string PropertyId { get; set; }

        [IndexField(Constants.IndexFields.PhaseId)]
        public string PhaseId { get; set; }

        [IndexField(Constants.IndexFields.PropertyReleaseToInternet)]
        public string ReleaseToInternet { get; set; }

        [IndexField(Constants.IndexFields.ReleaseToInternetDate)]
        public DateTime? ReleaseToInternetDate { get; set; }

        [IndexField(Constants.IndexFields.PropertyEstimatedCompletion)]
        public string PropertyEstimatedCompletion { get; set; }

        [IndexField(Constants.IndexFields.PropertyEstimatedCompletionFrom)]
        public string PropertyEstimatedCompletionFrom { get; set; }

        [IndexField(Constants.IndexFields.PropertyStatus)]
        public string PropertyStatus { get; set; }

        [IndexField(Constants.IndexFields.PropertyReleaseStartDate)]
        public DateTime? PropertyReleaseStartDate { get; set; }

        [IndexField(Constants.IndexFields.PropertyReleaseEndDate)]
        public DateTime? PropertyReleaseEndDate { get; set; }

        [IndexField(Constants.IndexFields.PropertyPrice)]
        public double? PropertyPrice { get; set; }

        [IndexField(Constants.IndexFields.PropertyType)]
        public string PropertyType { get; set; }

        [IndexField(Constants.IndexFields.PropertyNoOfBedrooms)]
        public int? PropertyNoOfBedrooms { get; set; }

        [IndexField(Constants.IndexFields.PropertyStyle)]
        public string PropertyStyle { get; set; }

        [IndexField(Constants.IndexFields.PropertyFloor)]
        public string PropertyFloor { get; set; }

        [IndexField(Constants.IndexFields.PropertyNumber)]
        public string PropertyNumber { get; set; }

        [IndexField(Constants.IndexFields.PropertyNoOfBathrooms)]
        public string PropertyNoOfBathrooms { get; set; }

        [IndexField(Constants.IndexFields.PropertySquareFootage)]
        public string PropertySquareFootage { get; set; }

        [IndexField(Constants.IndexFields.PropertyShowPrice)]
        public string PropertyShowPrice { get; set; }

        [IndexField(Constants.IndexFields.PropertySiteCode)]
        public string PropertySiteCode { get; set; }

        [IndexField(Constants.IndexFields.PropertyPlotCode)]
        public string PropertyPlotCode { get; set; }

        [IndexField(Constants.IndexFields.DynamicsPropertyId)]
        public string DynamicsPropertyId { get; set; }

        [IndexField(Constants.IndexFields.Created)]
        public new DateTime CreatedDate { get; set; }

        [IndexField(Constants.IndexFields.PropertyHelpToBuy)]
        public string HelpToBuy { get; set; }
    }
}