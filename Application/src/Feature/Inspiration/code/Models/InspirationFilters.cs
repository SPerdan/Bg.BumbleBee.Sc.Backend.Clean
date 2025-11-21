using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Inspiration.Models
{
    [ExcludeFromCodeCoverage]
    public class InspirationFilters
    {
        public InspirationFilters()
        {
            Developments = new List<InspirationFilter>();
            Categories = new InspirationFilterCategoryGroup();
        }

        public InspirationFilterCategoryGroup Categories { get; set; }

        public List<InspirationFilter> Developments { get; set; }
    }
}