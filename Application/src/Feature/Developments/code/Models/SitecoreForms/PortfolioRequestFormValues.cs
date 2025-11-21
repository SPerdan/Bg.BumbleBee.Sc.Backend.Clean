using Sitecore.Data.Items;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Developments.Models.SitecoreForms
{
    [ExcludeFromCodeCoverage]
    public class PortfolioRequestFormValues
    {
        public string DynamicDevelopmentId { get; set; }
        public string CurrentPageUrl { get; set; }
        public string FirstName { get; set; }
        public string Surname { get; set; }
        public string EmailAddress { get; set; }
        public string PhoneNoOpt { get; set; }
        public string PhoneNoMandatory { get; set; }
        public string FirstAddressLine { get; set; }
        public string SecondAddressLine { get; set; }
        public string Town { get; set; }
        public string County { get; set; }
        public string Postcode { get; set; }
        public string Countries { get; set; }
        public string TrackingDetails { get; set; }
        public string ContactTypeList { get; set; }
        public string PortfolioType { get; set; }
        public string GAClientID { get; set; }
        public Item Item { get; set; }
    }
}