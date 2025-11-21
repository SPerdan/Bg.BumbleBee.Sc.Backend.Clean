using Sitecore.Data.Items;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Inspiration.Models
{
    [ExcludeFromCodeCoverage]
    public class InspirationFilterCategoryGroup
    {
        public List<InspirationFilter> TopMenuItem { get; set; }

        public Dictionary<string, List<InspirationFilter>> MenuGroups { get; set; }
    }
}