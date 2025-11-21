using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.MyHomePlus.Models.OptionsAndChoices
{
    [ExcludeFromCodeCoverage]
    public class OptionsAndChoicesInfo
    {
        public string PlotCode { get; set; }
        public string SiteCode { get; set; }
        public string ChoicesSubmittedText { get; set; }
        public string ChoicesToBeMadeText { get; set; }
        public string ConfirmButtonText { get; set; }
        public string Language { get; set; }
        public string PageTitle { get; set; }
        public string PopupMessage { get; set; }
        public string ThankYouMessage { get; set; }
        public string ThankYouImage { get; set; }
        public string InfoSelected { get; set; }
        public string InfoWithOptionsActiveHeader { get; set; }
        public string InfoWithOptionsActive { get; set; }
        public string InfoWithOptionsActiveNonInteractive { get; set; }
        public string PageMode { get; set; }
        public bool IsPurchaser { get; set; }
    }
}