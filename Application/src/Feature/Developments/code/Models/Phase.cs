using Sitecore.Data.Fields;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Developments.Models
{
    [ExcludeFromCodeCoverage]
    public class Phase
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public ImageField Image { get; set; }
        public string PageUrl { get; set; }
        public string Available { get; set; }
        public string PriceRange { get; set; }
    }
}