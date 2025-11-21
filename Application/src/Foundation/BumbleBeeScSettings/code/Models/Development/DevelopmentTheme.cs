using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.BumbleBeeScSettings.Models.Development
{
    [ExcludeFromCodeCoverage]
    public class DevelopmentTheme
    {
        public string PrimaryColor { get; set; }
        public string SecondaryColor { get; set; }
        public string TertiaryColor { get; set; }
        public string PropertyTableLinkColor { get; set; }
    }
}