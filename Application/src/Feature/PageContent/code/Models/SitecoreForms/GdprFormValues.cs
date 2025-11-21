using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.PageContent.Models.SitecoreForms
{
    [ExcludeFromCodeCoverage]
    public class GdprFormValues
    {
        public string EmailAddress { get; set; }
        public string ConfirmEmail { get; set; }
        public string AgreeTerms { get; set; }
        public string ContactAboutNews { get; set; }
        public string ContactTypeList { get; set; }
    }
}