using Sitecore.Data.Items;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Developments.Models
{
    [ExcludeFromCodeCoverage]
    public class DevelopmentLogo
    {
        public Item CurrentItem { get; set; }
        public bool IsEditable { get; set; }
        public string LinkTitle { get; set; }
        public string Link { get; set; }
        public string Image { get; set; }
    }
}