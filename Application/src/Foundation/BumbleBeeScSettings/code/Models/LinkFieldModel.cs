using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.BumbleBeeScSettings.Models
{
    [ExcludeFromCodeCoverage]
    public class LinkFieldModel
    {
        public string Tooltip { get; set; }
        public string Target { get; set; }
        public string TargetUrl { get; set; }
        public string Text { get; set; }
    }
}