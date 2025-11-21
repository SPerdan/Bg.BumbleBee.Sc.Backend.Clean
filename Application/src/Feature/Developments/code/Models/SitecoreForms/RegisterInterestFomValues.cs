using Sitecore.Data.Items;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Developments.Models.SitecoreForms
{
    [ExcludeFromCodeCoverage]
    public class RegisterInterestFormValues
    {
        public string DevelopmentEmail { get; set; }
        public string CurrentPageUrl { get; set; }
        public string DynamicDevelopmentId { get; set; }
        public string FirstName { get; set; }
        public string Surname { get; set; }
        public string EmailAddress { get; set; }
        public string PhoneNoOpt { get; set; }
        public bool CheckboxRequestViewing { get; set; }
        public bool CheckBoxCallBack { get; set; }
        public bool CheckboxRequestBrochure { get; set; }
        public string ArrangeViewingDate { get; set; }
        public string PhoneNoMandatory { get; set; }
        public string CallbackTimeRadioButtons { get; set; }
        public string Brochure { get; set; }
        public string BrochurePostcode { get; set; }
        public string FirstAddressLine { get; set; }
        public string SecondAddressLine { get; set; }
        public string Town { get; set; }
        public string County { get; set; }
        public string Postcode { get; set; }
        public string Countries { get; set; }
        public string AgreeTerms { get; set; }
        public string ContactAboutNews { get; set; }
        public string ContactTypeList { get; set; }
        public string DevelopmentMarketingName { get; set; }
        public string PhaseMarketingName { get; set; }
        public string PropertySiteCode { get; set; }
        public string PropertyPlotCode { get; set; }
        public string TrackingDetails { get; set; }
        public string VisitType { get; set; }
        public string RecommendFriendEmail { get; set; }
        public string GAClientID { get; set; }
        public Item Item { get; set; }
    }
}