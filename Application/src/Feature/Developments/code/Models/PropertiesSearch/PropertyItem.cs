using Sitecore.Data;
using System;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Developments.Models.PropertiesSearch
{
    [ExcludeFromCodeCoverage]
    public class PropertyItem
    {
        public ID PropertyId { get; set; }
        public string DevelopmentId { get; set; }
        public string PhaseId { get; set; }
        public string ReleaseToInternet { get; set; }
        public DateTime? ReleaseToInternetDate { get; set; }
        public string PropertyEstimatedCompletion { get; set; }
        public string PropertyEstimatedCompletionFrom { get; set; }
        public string PropertyStatus { get; set; }
        public string PropertyReleaseStartDate { get; set; }
        public string PropertyReleaseEndDate { get; set; }
        public double? PropertyPrice { get; set; }
        public string PropertyType { get; set; }
        public int? PropertyNoOfBedrooms { get; set; }
        public string PropertyStyle { get; set; }
        public string PropertyFloor { get; set; }
        public string PropertyNumber { get; set; }
        public string PropertyNoOfBathrooms { get; set; }
        public string PropertySquareFootage { get; set; }
        public string PropertyShowPrice { get; set; }
        public string PropertySiteCode { get; set; }
        public string PropertyPlotCode { get; set; }
        public string MarketingNumber { get; set; }
        public string DynamicsPropertyId { set; get; }
        public string HelpToBuy { get; set; }
    }
}