using Sitecore.Data.Items;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Brand.Models
{
    [ExcludeFromCodeCoverage]
    public class AnchorNavigation
    {
        public IEnumerable<Item> Brands { get; set; }
        public Item AnchorNavigationBrand { get; set; }
    }
}