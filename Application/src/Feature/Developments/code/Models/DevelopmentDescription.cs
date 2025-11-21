using Sitecore.Data.Items;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Developments.Models
{
    [ExcludeFromCodeCoverage]
    public class DevelopmentDescription
    {
        public Item DataSource { get; set; }

        public string PriceRange { get; set; }
    }
}