using Sitecore.Data.Items;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.MyHomePlus.Models.Developments
{
    [ExcludeFromCodeCoverage]
    public class DevelopmentLogo
    {
        public Item CurrentItem { get; set; }
        
        public string Image { get; set; }

        public bool IsVisible { get; set; }
    }
}