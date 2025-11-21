using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Developments.Models.LocalArea
{
    [ExcludeFromCodeCoverage]
    public class LocalAreaConfig
    {
        public string ApplyButtonAriaLabel { get; set; }
        public string ApplyButtonLabel { get; set; }
        public string ButtonOnMobile { get; set; }
        public string ButtonOnMobileAriaLabel { get; set; }
        public string CancelButtonAriaLabel { get; set; }
        public string CancelButtonLabel { get; set; }
        public string ClearAllLabel { get; set; }
        public string SelectAllLabel { get; set; }
        public int ZoomLevel { get; set; }
    }
}